using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace ComputerShop_Team6
{
    public partial class frmDashboard : Form
    {
        // TODO: Replace with your real SQL Server connection string
        private readonly string _connString = "YOUR_CONNECTION_STRING";

        private readonly List<BarPoint> _chartData = new List<BarPoint>();
        private readonly List<RectangleF> _barRects = new List<RectangleF>();
        private int _hoveredIndex = -1;

        private class BarPoint
        {
            public DateTime Date { get; set; }
            public decimal Value { get; set; }
        }

        public frmDashboard()
        {
            InitializeComponent();

            typeof(Panel).InvokeMember(
                "DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                pnlChart,
                new object[] { true });
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            SetDateRange(7);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void btn7Days_Click(object sender, EventArgs e)
        {
            SetDateRange(7);
        }

        private void btn30Days_Click(object sender, EventArgs e)
        {
            SetDateRange(30);
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("From date cannot be later than To date.", "Invalid Date Range",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadDashboardData();
        }

        private void SetDateRange(int days)
        {
            dtpTo.Value = DateTime.Today;
            dtpFrom.Value = DateTime.Today.AddDays(-(days - 1));
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            // Preview sample data until you put your SQL connection string in _connString
            if (string.IsNullOrWhiteSpace(_connString) || _connString == "YOUR_CONNECTION_STRING")
            {
                LoadSamplePreviewData();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();

                    // Adjust table/column names if yours differ in SQL Server
                    lblTotalProducts.Text = GetCount(conn, "SELECT COUNT(*) FROM Products").ToString("N0");
                    lblTotalCategories.Text = GetCount(conn, "SELECT COUNT(*) FROM Categories").ToString("N0");
                    lblTotalUsers.Text = GetCount(conn, "SELECT COUNT(*) FROM Users").ToString("N0");

                    string chartQuery = @"
                        SELECT 
                            CAST(InvoiceDate AS DATE) AS SaleDate,
                            ISNULL(SUM(TotalAmount), 0) AS DailyTotal
                        FROM Invoices
                        WHERE CAST(InvoiceDate AS DATE) BETWEEN @FromDate AND @ToDate
                        GROUP BY CAST(InvoiceDate AS DATE)
                        ORDER BY SaleDate ASC";

                    _chartData.Clear();
                    using (SqlCommand cmd = new SqlCommand(chartQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                _chartData.Add(new BarPoint
                                {
                                    Date = Convert.ToDateTime(reader["SaleDate"]),
                                    Value = Convert.ToDecimal(reader["DailyTotal"])
                                });
                            }
                        }
                    }
                }

                _hoveredIndex = -1;
                pnlChart.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dashboard data:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetCount(SqlConnection conn, string query)
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                object result = cmd.ExecuteScalar();
                return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
            }
        }

        private void LoadSamplePreviewData()
        {
            lblTotalProducts.Text = "148";
            lblTotalCategories.Text = "12";
            lblTotalUsers.Text = "6";

            _chartData.Clear();
            DateTime start = dtpFrom.Value.Date;
            DateTime end = dtpTo.Value.Date;
            int[] samplePattern = { 420, 680, 510, 790, 640, 920, 1180, 730, 890, 1050 };

            int i = 0;
            for (DateTime d = start; d <= end && i < 60; d = d.AddDays(1), i++)
            {
                _chartData.Add(new BarPoint
                {
                    Date = d,
                    Value = samplePattern[i % samplePattern.Length]
                });
            }

            _hoveredIndex = -1;
            pnlChart.Invalidate();
        }

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;

            using (Pen borderPen = new Pen(Color.FromArgb(226, 232, 240), 1))
            {
                e.Graphics.DrawRectangle(borderPen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            _barRects.Clear();

            int w = pnlChart.Width;
            int h = pnlChart.Height;
            if (w < 120 || h < 100) return;

            if (_chartData.Count == 0)
            {
                using (Font emptyFont = new Font("Segoe UI", 10F))
                using (SolidBrush emptyBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("No data found for the selected date range.", emptyFont, emptyBrush,
                        new RectangleF(0, 0, w, h), sf);
                }
                return;
            }

            const float padLeft = 58f;
            const float padRight = 18f;
            const float padTop = 28f;
            const float padBottom = 34f;

            float plotW = w - padLeft - padRight;
            float plotH = h - padTop - padBottom;
            if (plotW <= 20 || plotH <= 20) return;

            decimal rawMax = 0m;
            foreach (BarPoint pt in _chartData)
            {
                if (pt.Value > rawMax) rawMax = pt.Value;
            }
            if (rawMax <= 0m) rawMax = 100m;

            double maxVal = Math.Ceiling((double)rawMax / 100.0) * 100.0;
            if (maxVal < 10) maxVal = 10;

            using (Font axisFont = new Font("Segoe UI", 8.5F))
            using (Font valFont = new Font("Segoe UI", 8F, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
            using (SolidBrush valBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
            using (Pen gridPen = new Pen(Color.FromArgb(234, 238, 244), 1f))
            using (Pen basePen = new Pen(Color.FromArgb(203, 213, 225), 1f))
            using (StringFormat rightAlign = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            using (StringFormat centerAlign = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near })
            {
                gridPen.DashStyle = DashStyle.Dash;

                const int ticks = 4;
                for (int i = 0; i <= ticks; i++)
                {
                    float y = padTop + plotH - (plotH * i / ticks);
                    double tickVal = maxVal * i / ticks;
                    g.DrawLine(i == 0 ? basePen : gridPen, padLeft, y, w - padRight, y);
                    g.DrawString("$" + tickVal.ToString("N0"), axisFont, textBrush,
                        new RectangleF(0, y - 10, padLeft - 8, 20), rightAlign);
                }

                float slotW = plotW / _chartData.Count;
                float barW = Math.Max(6f, Math.Min(42f, slotW * 0.58f));
                int labelStep = Math.Max(1, _chartData.Count / 10);

                for (int i = 0; i < _chartData.Count; i++)
                {
                    BarPoint pt = _chartData[i];
                    float ratio = (float)((double)pt.Value / maxVal);
                    float barH = Math.Max(2f, ratio * plotH);
                    float x = padLeft + i * slotW + (slotW - barW) / 2f;
                    float y = padTop + plotH - barH;
                    RectangleF rect = new RectangleF(x, y, barW, barH);
                    _barRects.Add(rect);

                    Color barColor = (i == _hoveredIndex)
                        ? Color.FromArgb(37, 99, 235)
                        : Color.FromArgb(59, 130, 246);

                    using (SolidBrush barBrush = new SolidBrush(barColor))
                    {
                        FillTopRoundedRect(g, barBrush, rect, 5f);
                    }

                    if (slotW >= 36f)
                    {
                        g.DrawString("$" + pt.Value.ToString("N0"), valFont, valBrush,
                            new RectangleF(x - 12, y - 18, barW + 24, 16), centerAlign);
                    }

                    if (i % labelStep == 0 || i == _chartData.Count - 1)
                    {
                        string dateText = pt.Date.ToString("dd/MM");
                        g.DrawString(dateText, axisFont, textBrush,
                            new RectangleF(x - 16, padTop + plotH + 6, barW + 32, 20), centerAlign);
                    }
                }
            }

            if (_hoveredIndex >= 0 && _hoveredIndex < _chartData.Count && _hoveredIndex < _barRects.Count)
            {
                BarPoint hovered = _chartData[_hoveredIndex];
                RectangleF bar = _barRects[_hoveredIndex];
                string tip = string.Format("{0:dd/MM/yyyy} : ${1:N2}", hovered.Date, hovered.Value);

                using (Font tipFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                {
                    SizeF sz = g.MeasureString(tip, tipFont);
                    float tipW = sz.Width + 16;
                    float tipH = sz.Height + 10;
                    float tipX = Math.Max(4f, Math.Min(w - tipW - 4f, bar.X + bar.Width / 2f - tipW / 2f));
                    float tipY = Math.Max(2f, bar.Y - tipH - 6f);

                    RectangleF tipRect = new RectangleF(tipX, tipY, tipW, tipH);
                    using (SolidBrush tipBg = new SolidBrush(Color.FromArgb(15, 23, 42)))
                    using (SolidBrush tipFg = new SolidBrush(Color.White))
                    using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        FillRoundedRect(g, tipBg, tipRect, 5f);
                        g.DrawString(tip, tipFont, tipFg, tipRect, sf);
                    }
                }
            }
        }

        private void pnlChart_MouseMove(object sender, MouseEventArgs e)
        {
            int found = -1;
            for (int i = 0; i < _barRects.Count; i++)
            {
                RectangleF hitBox = new RectangleF(_barRects[i].X - 4, 0, _barRects[i].Width + 8, pnlChart.Height);
                if (hitBox.Contains(e.Location))
                {
                    found = i;
                    break;
                }
            }

            if (found != _hoveredIndex)
            {
                _hoveredIndex = found;
                pnlChart.Cursor = (_hoveredIndex >= 0) ? Cursors.Hand : Cursors.Default;
                pnlChart.Invalidate();
            }
        }

        private void pnlChart_MouseLeave(object sender, EventArgs e)
        {
            if (_hoveredIndex != -1)
            {
                _hoveredIndex = -1;
                pnlChart.Cursor = Cursors.Default;
                pnlChart.Invalidate();
            }
        }

        private void FillTopRoundedRect(Graphics g, Brush brush, RectangleF rect, float radius)
        {
            float r = Math.Min(radius, Math.Min(rect.Width / 2f, rect.Height / 2f));
            if (r <= 0.5f)
            {
                g.FillRectangle(brush, rect);
                return;
            }

            using (GraphicsPath path = new GraphicsPath())
            {
                float d = r * 2f;
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
                path.CloseFigure();
                g.FillPath(brush, path);
            }
        }

        private void FillRoundedRect(Graphics g, Brush brush, RectangleF rect, float radius)
        {
            float r = Math.Min(radius, Math.Min(rect.Width / 2f, rect.Height / 2f));
            if (r <= 0.5f)
            {
                g.FillRectangle(brush, rect);
                return;
            }

            float d = r * 2f;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                g.FillPath(brush, path);
            }
        }
    }
}