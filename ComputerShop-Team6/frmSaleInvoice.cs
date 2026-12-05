using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShop_Team6
{
    public partial class frmSaleInvoice : Form
    {
        SqlConnection conn = DbConnection.GetSqlConnection();
        Functions myfunction = new Functions();
        public frmSaleInvoice()
        {
            InitializeComponent();
        }
        private void ApplyModernFormTheme()
        {
            this.BackColor = Color.FromArgb(243, 244, 246); // #F3F4F6 light canvas

            myfunction.ApplyModernLabels(this);
            myfunction.ApplyModernInputs(this);
            myfunction.ApplyModernDgvStyle(dgviewInovice);

            //StyleActionButton(btnaddnew, Color.FromArgb(0, 102, 204));      // Blue: Add New
            //StyleActionButton(btnupdate, Color.FromArgb(16, 185, 129));  // Green: Update
            //StyleActionButton(btndelete, Color.FromArgb(239, 68, 68));   // Red: Delete
                                                                         // StyleActionButton(btnbrowse, Color.FromArgb(239, 246, 255), Color.FromArgb(0, 102, 204));
        }
        private void StyleActionButton(Button btn, Color backColor, Color? foreColor = null)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor ?? Color.White;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }
        private void ShowInvoice(int status)
        {
            SqlCommand cmd = new SqlCommand("sp_show_invoice", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@status", status);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();

            adapter.Fill(ds, "Invoices");
            dgviewInovice.DataSource = ds.Tables["Invoices"];
            dgviewInovice.Columns[2].Visible = false;
            dgviewInovice.Columns[4].Visible = false;
            //dgviewInovice.Columns[7].Visible = false;
            //dgviewInovice.Columns[11].Visible = false;
            dgviewInovice.ClearSelection();

        }
        private void frmSaleInvoice_Load(object sender, EventArgs e)
        {
            ApplyModernFormTheme();
            ShowInvoice(1);
        }
    }
}
