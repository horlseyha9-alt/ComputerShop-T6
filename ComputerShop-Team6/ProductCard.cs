using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShop_Team6
{
    public partial class ProductCard : UserControl
    {
        public event EventHandler AddToCartClicked;
        public event EventHandler DetailClicked;
        public ProductCard()
        {
            InitializeComponent();
            // Trigger selection when clicking the Detail button or anywhere on the card
            btnDetail.Click += (s, e) => OnSelectProduct?.Invoke(this, e);
            pnShowProduct.Click += (s, e) => OnSelectProduct?.Invoke(this, e);
            this.BackColor = Color.White;
            this.Padding = new Padding(14);
            this.DoubleBuffered = true; // Smooth rendering
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = _cardBackColor;
            Padding = new Padding(12);

            ApplyModernStyle();
            HookEvents();
        }
       
       

        //private GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        //{
        //    GraphicsPath path = new GraphicsPath();
        //    int diameter = radius * 2;

        //    path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        //    path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        //    path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        //    path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        //    path.CloseFigure();

        //    return path;
        //}
      
        public void ApplyModernStyle()
    {
        Font = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);

        foreach (Control ctrl in GetAllControls(this))
        {
            if (ctrl is Panel pnl)
            {
                pnl.BackColor = Color.Transparent;
            }
            else if (ctrl is PictureBox pic)
            {
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.BackColor = _softSurface;
            }
            else if (ctrl is Button btn)
            {
                StyleButton(btn);
            }
            else if (ctrl is Label lbl)
            {
                StyleLabel(lbl);
            }
        }
    }

        private void StyleButton(Button btn)
        {
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold, GraphicsUnit.Point);
            btn.Padding = new Padding(0);

            bool isAddToCart = btn.Name.IndexOf("cart", StringComparison.OrdinalIgnoreCase) >= 0
                            || btn.Text.IndexOf("cart", StringComparison.OrdinalIgnoreCase) >= 0;

            if (isAddToCart)
            {
                btn.Text = "Add";
                btn.BackColor = _primaryColor; // Indigo #4F46E5
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
            }
            else
            {
                btn.BackColor = _secondaryBg; // Light Slate #F1F5F9
                btn.ForeColor = _textPrimary; // Dark Slate #0F172A
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = _borderColor;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(203, 213, 225);
            }

            btn.Invalidate();
        }

        private void StyleLabel(Label lbl)
    {
        string key = (lbl.Name + " " + lbl.Text).ToLowerInvariant();

        if (key.Contains("price") || lbl.Text.TrimStart().StartsWith("$"))
        {
            lbl.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold, GraphicsUnit.Point);
            lbl.ForeColor = _primaryColor;
        }
        else if (key.Contains("stock"))
        {
            lbl.Font = new Font("Segoe UI", 9f, FontStyle.Bold, GraphicsUnit.Point);
            lbl.ForeColor = _stockGreen;
        }
        else if (key.Contains("cate") || key.Contains("sku"))
        {
            lbl.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold, GraphicsUnit.Point);
            lbl.ForeColor = _textSecondary;
        }
        else if (key.Contains("name") || lbl.Font.Size >= 11f)
        {
            lbl.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold, GraphicsUnit.Point);
            lbl.ForeColor = _textPrimary;
            lbl.AutoEllipsis = true;
        }
        else
        {
            lbl.Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
            lbl.ForeColor = _textSecondary;
        }
    }

    private void HookEvents()
    {
            foreach (Button btn in GetAllControls(this).OfType<Button>())
            {
                bool isAddToCart = btn.Name.IndexOf("cart", StringComparison.OrdinalIgnoreCase) >= 0
                                || btn.Text.IndexOf("cart", StringComparison.OrdinalIgnoreCase) >= 0;

                if (isAddToCart)
                {
                    btn.Click -= OnAddToCartButtonClick;
                    btn.Click += OnAddToCartButtonClick;
                }
                else
                {
                    btn.Click -= OnDetailButtonClick;
                    btn.Click += OnDetailButtonClick;
                }
            }
        }

    private void OnAddToCartButtonClick(object sender, EventArgs e)
    {
            if (IsDarkTheme) return;
            AddToCartClicked?.Invoke(this, EventArgs.Empty);
           
    }

    private void OnDetailButtonClick(object sender, EventArgs e)
    {
        DetailClicked?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int radius = 12;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color activeBorder = IsDarkTheme ? _darkBorder : _lightBorder;

            using (GraphicsPath path = GetRoundedRectPath(rect, radius))
            using (Pen borderPen = new Pen(activeBorder, 1.5f))
            {
                Region = new Region(path);
                e.Graphics.DrawPath(borderPen, path);
            }
        }
        private static GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        private static System.Collections.Generic.IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;
                foreach (Control grandChild in GetAllControls(child))
                {
                    yield return grandChild;
                }
            }
        }
        public bool IsDarkTheme => _stock <= 0;
        // Modern light-mode palette
        private readonly Color _cardBackColor = Color.White;
        private readonly Color _borderColor = Color.FromArgb(226, 232, 240);   // #E2E8F0
        private readonly Color _softSurface = Color.FromArgb(248, 250, 252);   // #F8FAFC
        private readonly Color _primaryColor = Color.FromArgb(79, 70, 229);    // #4F46E5 (Indigo)
        private readonly Color _secondaryBg = Color.FromArgb(241, 245, 249);   // #F1F5F9
        private readonly Color _textPrimary = Color.FromArgb(15, 23, 42);      // #0F172A
        private readonly Color _textSecondary = Color.FromArgb(100, 116, 139); // #64748B
        private readonly Color _stockGreen = Color.FromArgb(22, 163, 74);      // #16A34A
                                                                               // Light palette
        private readonly Color _lightCardBg = Color.White;
        private readonly Color _lightBorder = Color.FromArgb(226, 232, 240);   // #E2E8F0
        private readonly Color _lightSurface = Color.FromArgb(248, 250, 252);  // #F8FAFC
        private readonly Color _lightPrimary = Color.FromArgb(79, 70, 229);   // #4F46E5
        private readonly Color _lightSecondaryBg = Color.FromArgb(241, 245, 249);
        private readonly Color _lightTextPrimary = Color.FromArgb(15, 23, 42);
        private readonly Color _lightTextSecondary = Color.FromArgb(100, 116, 139);
       // private readonly Color _stockGreen = Color.FromArgb(22, 163, 74);
        // Dark palette (when Stock is less than 0)
        private readonly Color _darkCardBg = Color.FromArgb(30, 41, 59);       // #1E293B
        private readonly Color _darkBorder = Color.FromArgb(71, 85, 105);      // #475569
        private readonly Color _darkSurface = Color.FromArgb(15, 23, 42);      // #0F172A
        private readonly Color _darkSecondaryBg = Color.FromArgb(51, 65, 85);  // #334155
        private readonly Color _darkTextPrimary = Color.FromArgb(248, 250, 252);
        private readonly Color _darkTextSecondary = Color.FromArgb(148, 163, 184);
        private readonly Color _darkDangerText = Color.FromArgb(248, 113, 113);
        //  public bool IsDarkTheme => _stock < 0;
        public void ApplyThemeByStock()
        {
            bool dark = IsDarkTheme;

            BackColor = dark ? _darkCardBg : _lightCardBg;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);

            foreach (Control ctrl in GetAllControls(this))
            {
                if (ctrl is Panel pnl)
                {
                    pnl.BackColor = Color.Transparent;
                }
                else if (ctrl is PictureBox pic)
                {
                    pic.SizeMode = PictureBoxSizeMode.Zoom;
                    pic.BackColor = dark ? _darkSurface : _lightSurface;
                }
                else if (ctrl is Button btn)
                {
                    StyleButton(btn, dark);
                }
                else if (ctrl is Label lbl)
                {
                    StyleLabel(lbl, dark);
                }
            }

            Invalidate();
        }
        private void StyleButton(Button btn, bool dark)
        {
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold, GraphicsUnit.Point);

            bool isAddToCart = btn.Name.IndexOf("cart", StringComparison.OrdinalIgnoreCase) >= 0
                            || btn.Text.IndexOf("cart", StringComparison.OrdinalIgnoreCase) >= 0;

            if (isAddToCart)
            {
                btn.Text = "Add Cart";
                btn.FlatAppearance.BorderSize = 0;

                if (dark)
                {
                    btn.BackColor = Color.FromArgb(51, 65, 85);
                    btn.ForeColor = Color.FromArgb(148, 163, 184);
                    btn.Enabled = false;
                }
                else
                {
                    btn.BackColor = _lightPrimary;
                    btn.ForeColor = Color.White;
                    btn.Enabled = true;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
                }
            }
            else
            {
                btn.BackColor = dark ? _darkSecondaryBg : _lightSecondaryBg;
                btn.ForeColor = dark ? _darkTextPrimary : _lightTextPrimary;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = dark ? _darkBorder : _lightBorder;
                btn.FlatAppearance.MouseOverBackColor = dark
                    ? Color.FromArgb(71, 85, 105)
                    : Color.FromArgb(226, 232, 240);
            }

            btn.Invalidate();
        }

        private void StyleLabel(Label lbl, bool dark)
        {
            string key = (lbl.Name + " " + lbl.Text).ToLowerInvariant();

            if (key.Contains("price") || lbl.Text.TrimStart().StartsWith("$"))
            {
                lbl.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold, GraphicsUnit.Point);
                lbl.ForeColor = dark ? _darkTextPrimary : _lightPrimary;
            }
            else if (key.Contains("stock"))
            {
                lbl.Font = new Font("Segoe UI", 9f, FontStyle.Bold, GraphicsUnit.Point);
                lbl.ForeColor = dark ? _darkDangerText : _stockGreen;
            }
            else if (key.Contains("cate") || key.Contains("sku"))
            {
                lbl.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold, GraphicsUnit.Point);
                lbl.ForeColor = dark ? _darkTextSecondary : _lightTextSecondary;
            }
            else if (key.Contains("name") || lbl.Font.Size >= 11f)
            {
                lbl.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold, GraphicsUnit.Point);
                lbl.ForeColor = dark ? _darkTextPrimary : _lightTextPrimary;
                lbl.AutoEllipsis = true;
            }
            else
            {
                lbl.Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
                lbl.ForeColor = dark ? _darkTextSecondary : _lightTextSecondary;
            }
        }
        public event EventHandler OnSelectProduct;

        public int ProductId { get; set; }

        public string Category
        {
            get => lblCategory.Text;
            set => lblCategory.Text = value;
        }

        public string Sku
        {
            get => lblSKU.Text;
            set => lblSKU.Text = value;
        }

        public string _ProductName
        {
            get => lblProductName.Text;
            set => lblProductName.Text = value;
        }

        private decimal _salePrice;
        public decimal SalePrice
        {
            get => _salePrice;
            set
            {
                _salePrice = value;
                lblSalePrice.Text = value.ToString("C2"); // Formats as $0.00
            }
        }

        private int _stock;
        public int Stock
        {
            get => _stock;
            set
            {
                _stock = value;
                lblStock.Text = $"Stock: {value}";
                ApplyThemeByStock();
            }
        }
        private Image Photo;
        public Image ProductImage
        {
            get => pbProductPhoto.Image;
            set => pbProductPhoto.Image = value;
        }


        private void pnShowProduct_Paint(object sender, PaintEventArgs e)
        {
           // GetRoundedRectPath(pnShowProduct.ClientRectangle, 12);
        }
        CartItem cart = new CartItem();
        private void btnAddtocart_Click(object sender, EventArgs e)
        => AddToCartClicked?.Invoke(this, EventArgs.Empty);
        
        
    
        private void btnDetail_Click(object sender, EventArgs e)
            => DetailClicked?.Invoke(this, EventArgs.Empty);
        
    }
    
}
