using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ComputerShop_Team6.frmInvoice;

namespace ComputerShop_Team6
{
    public partial class frmSale : Form
    {
        public frmSale()
        {
            InitializeComponent();
            TextBox discountBox = FindDiscountTextBox();
            if (discountBox != null)
            {
                discountBox.TextChanged -= txtDiscount_TextChanged;
                discountBox.TextChanged += txtDiscount_TextChanged;
            }

            RecalculateCartTotals();
        }
        public event EventHandler ProductClicked;
        private void HookClickEvents(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button) continue; // Keep Detail button separate
                c.Click += (s, e) => ProductClicked?.Invoke(this, EventArgs.Empty);
                HookClickEvents(c);
            }
        }

        Functions fn = new Functions();
        SqlConnection conn = DbConnection.GetSqlConnection();
        private void frmSale_Load(object sender, EventArgs e)
        {

            ToggleEmptyCartLabel();
            LoadProducts();
            ApplyModernFormTheme();
            Show_Customer();
            Show_Employee(1);
        }
        private TextBox FindDiscountTextBox()
        {
            return GetControlsRecursive(pnCart)
                .OfType<TextBox>()
                .FirstOrDefault(tb => tb.Name.IndexOf("discount", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private Label FindRightSideValueLabel(string rowKeyword)
        {
            var labels = GetControlsRecursive(pnCart).OfType<Label>().ToList();

            // Find the caption label on the left (e.g., "SubTotal", "Discount", "Total")
            Label caption = labels.FirstOrDefault(l =>
                l.Text.Trim().Equals(rowKeyword, StringComparison.OrdinalIgnoreCase) ||
                l.Name.IndexOf(rowKeyword, StringComparison.OrdinalIgnoreCase) >= 0);

            if (caption == null) return null;

            // Find the label on the same horizontal row (similar Top) but further right (greater Left)
            return labels
                .Where(l => l != caption && Math.Abs(l.Top - caption.Top) <= 15 && l.Left > caption.Left)
                .OrderByDescending(l => l.Left)
                .FirstOrDefault();
        }

        private void RecalculateCartTotals()
        {
            decimal subTotal = 0m;
            foreach (CartItem item in flpProductCard.Controls.OfType<CartItem>())
            {
                subTotal += item.SalePrice  * item.Quantity;
            }

            TextBox discountBox = FindDiscountTextBox();
            decimal discount = 0m;
            if (discountBox != null && decimal.TryParse(discountBox.Text.Trim(), out decimal parsedDiscount))
            {
                discount = Math.Max(0m, parsedDiscount);
            }

            if (discount > subTotal)
                discount = subTotal;

            decimal total = Math.Max(0m, subTotal - discount);
            Label subTotalLbl = FindRightSideValueLabel("SubTotal");
            Label discountLbl = FindRightSideValueLabel("Discount");
            Label totalLbl = FindRightSideValueLabel("Total");
            // Assign directly if you know the exact names, or fall back to finding by text/position
            if (lblSubTotal != null)
                lblSubTotal.Text = subTotal.ToString("C2");

            if (lblDiscount != null)
                lblDiscount.Text = discount.ToString("C2");

            if (lblTotal != null)
                lblTotal.Text = total.ToString("C2");
            
        }

        private static IEnumerable<Control> GetControlsRecursive(Control parent)
        {
            if (parent == null) yield break;

            foreach (Control child in parent.Controls)
            {
                yield return child;
                foreach (Control grandChild in GetControlsRecursive(child))
                {
                    yield return grandChild;
                }
            }
        }
        private void ApplyModernFormTheme()
        {
            this.BackColor = Color.FromArgb(243, 244, 246); // #F3F4F6 light canvas

            //fn.ApplyModernLabels(this);
            //fn.ApplyModernInputs(this);
            // fn.ApplyModernDgvStyle(dgviewProduct);

            StyleActionButton(btnCompleteSale, Color.FromArgb(0, 102, 204));      // Blue: Add New
            //StyleActionButton(btnUpdate, Color.FromArgb(16, 185, 129));  // Green: Update
            //StyleActionButton(btnDelete, Color.FromArgb(239, 68, 68));   // Red: Delete
            //StyleActionButton(btnBrowe, Color.FromArgb(239, 246, 255), Color.FromArgb(0, 102, 204));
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
        private void AddProductToCart(int productId, string productName, decimal price, int stock)
        {
            if (stock <= 0) return;

            // 1. Check if this product is already in the cart FlowLayoutPanel
            CartItem existingItem = flpProductCard.Controls
                .OfType<CartItem>()
                .FirstOrDefault(item => item.ProductId == productId);

            if (existingItem != null)
            {
                if (existingItem.Quantity < existingItem.MaxStock)
                {
                    existingItem.Quantity++;
                    UpdateCartState();
                }
                return;
            }

            // 2. កំណត់ Padding, Width និង Margin ពេលបង្កើត CartItem ថ្មី
            flpProductCard.Padding = new Padding(0, 0, 0, 0);

            int scrollBarWidth = flpProductCard.VerticalScroll.Visible
                ? SystemInformation.VerticalScrollBarWidth
                : 0;

            int itemWidth = flpProductCard.ClientSize.Width - scrollBarWidth - 4;


            // 2. Otherwise create a new CartItem control
            CartItem cartItem = new CartItem
            {
                Width = flpProductCard.ClientSize.Width - 16,
                Margin = new Padding(0, 0, 0, 8)
            };
            cartItem.SetProduct(productId, productName, price, qty: 1, maxStock: stock);
            cartItem.QuantityChanged += (s, e) =>
            {
                UpdateCartState();
                RecalculateCartTotals();
            };
            cartItem.QuantityChanged += (s, e) => UpdateCartState();
            cartItem.RemoveClicked += (s, e) =>
            {
                flpProductCard.Controls.Remove(cartItem);
                cartItem.Dispose();
                UpdateCartState();
                RecalculateCartTotals();
            };

            flpProductCard.Controls.Add(cartItem);
            UpdateCartState();
            RecalculateCartTotals();
        }

        private void UpdateCartState()
        {
            bool hasItems = flpProductCard.Controls.OfType<CartItem>().Any();

            // Hide "No item yet" when items exist, show it when cart is empty[cite: 8]
            if (lblNoItem != null)
            {
                lblNoItem.Visible = !hasItems;
            }

            // Optional: update a total label if you have one
            decimal grandTotal = flpProductCard.Controls
                .OfType<CartItem>()
                .Sum(item => item.LineTotal);

            // lblTotal.Text = grandTotal.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
        }
        private Image ByteArrayToImage(byte[] imageBytes)
        {
            if (imageBytes == null || imageBytes.Length == 0)
                return null;

            using (MemoryStream ms = new MemoryStream(imageBytes))
            {
                return Image.FromStream(ms);
            }
        }
        private void LoadProducts(string searchKeyword = "")
        {
            flpProduct.Controls.Clear();

            string query = @"
        SELECT 
            p.ProductId,
            ISNULL(c.CategoryName, '') AS CategoryName,
            p.SKU,
            p.ProductName,
            p.SalePrice,
            p.QtyInStock,
            p.Photo
        FROM tblProduct p
        LEFT JOIN tblCategory c ON p.CategoryId = c.CategoryId
        WHERE p.Status = 1 AND (p.ProductName LIKE @search OR p.SKU LIKE @search)";

            using (SqlConnection conn = DbConnection.GetSqlConnection()) // or new DbConnection().GetConnection()
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@search", $"%{searchKeyword}%");
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ProductCard card = new ProductCard
                        {
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            Category = reader["CategoryName"].ToString(),
                            Sku = reader["SKU"].ToString(),
                            _ProductName = reader["ProductName"].ToString(),
                            SalePrice = Convert.ToDecimal(reader["SalePrice"]),
                            Stock = Convert.ToInt32(reader["QtyInStock"]),
                            ProductImage = reader["Photo"] != DBNull.Value
        ? ByteArrayToImage((byte[])reader["Photo"])
        : null,
                            Margin = new Padding(8)
                        };

                        card.OnSelectProduct += (s, e) =>
                        {
                            ProductCard selected = (ProductCard)s;
                            int itemWidth = Math.Max(150, flpProductCard.ClientSize.Width - flpProductCard.Padding.Horizontal - 6);
                            CartItem item = new CartItem
                            {
                                // = flpProductCard.ClientSize.Width - 6 // Use flpCartItem or flpCartItems to match your designer
                                Width = itemWidth,
                                Margin = new Padding(0, 0, 0, 6)
                            };

                            item.SetProduct(selected.ProductId, selected._ProductName, selected.SalePrice, selected.Stock);
                            // flpProductCard.Controls.Add(item);
                            lblNoItem.Visible = false;
                            //AddToCart(selected.ProductId, selected.ProductName, selected.SalePrice, selected.Stock);
                        };
                        // In MainForm.cs when building each ProductCard
                        card.Stock = Convert.ToInt32(reader["QtyInStock"]);
                        card.AddToCartClicked += (s, args) =>
                        {
                            AddProductToCart(card.ProductId, card._ProductName, card.SalePrice, card.Stock);
                        };

                        flpProduct.Controls.Add(card);


                    }
                }
            }
        }
        private void pnShowProduct_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtSearchProduct_TextChanged(object sender, EventArgs e)
        {
            LoadProducts(txtSearchProduct.Text);
        }



        private void ToggleEmptyCartLabel()
        {
            int count = 0;
            foreach (Control ctrl in flpProductCard.Controls)
            {
                if (ctrl is CartItem) count++;
            }
            lblNoItem.Visible = (count == 0);
        }
        private void Show_Customer()
        {
            // Uses your existing 'conn' object directly
            SqlCommand cmd = new SqlCommand("sp_show_customer", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@available", available); // Assuming you want to show active categories

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            // Bind data to the ComboBox
            cboCustomer.DataSource = dt;
            cboCustomer.DisplayMember = "CustomerName";
            cboCustomer.ValueMember = "CustomerId";

            cboCustomer.SelectedIndex = -1; // Optional: to not select any item initially
        }
        private void Show_Employee(int status)
        {
            // Uses your existing 'conn' object directly
            SqlCommand cmd = new SqlCommand("sp_show_emp", conn);
            cmd.Parameters.AddWithValue("@status", status); // Assuming you want to show active products
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@status", status); // Assuming you want to show active categories

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            // Bind data to the ComboBox
            cboCashier.DataSource = dt;
            cboCashier.DisplayMember = "EmpName";
            cboCashier.ValueMember = "EmpId";

            cboCashier.SelectedIndex = -1; // Optional: leaves it unselected by default
        }
        public class InvoiceData
        {
            public int InvoiceId { get; set; }
           // public string InvoiceNumber { get; set; } = string.Empty;
            public int CustomerId { get; set; }
            public string CustomerName { get; set; } = string.Empty;
            public int CashierId { get; set; }
            public string CashierName { get; set; } = string.Empty;
            public DateTime SaleDate { get; set; }
            public decimal SubTotal { get; set; }
            public decimal Discount { get; set; }
            public decimal TotalAmount { get; set; }
            public decimal PaidAmount { get; set; }
        }
        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            RecalculateCartTotals();
        }
        //MainForm main = new MainForm();
      //  frmSaleInvoice saleinvoice = new frmSaleInvoice();
        frmInvoice invoice = new frmInvoice();
        private void btnCompleteSale_Click(object sender, EventArgs e)
        {

        }

        private void btnCompleteSale_Click_1(object sender, EventArgs e)
        {
            MainForm activeMain = this.ParentForm as MainForm
    ?? this.FindForm() as MainForm
    ?? Application.OpenForms.OfType<MainForm>().FirstOrDefault();

            if (string.IsNullOrEmpty(cboCustomer.Text))
            {
                MessageBox.Show("Please select Customer!", "Required Customer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboCustomer.Focus();
                return;
            }
            else if (string.IsNullOrEmpty(cboCashier.Text))
            {
                MessageBox.Show("Please select Cashier!", "Required Cashier", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboCashier.Focus();
                return;
            }

            try
            {
                int customerId = cboCustomer.SelectedValue != null &&
                                 int.TryParse(cboCustomer.SelectedValue.ToString(), out int cId)
                    ? cId
                    : 0;

                int empId = cboCashier.SelectedValue != null &&
                            int.TryParse(cboCashier.SelectedValue.ToString(), out int eId)
                    ? eId
                    : 0;

                decimal.TryParse(lblSubTotal.Text.Trim(), NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal subTotal);
                decimal.TryParse(lblDiscount.Text.Trim(), NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal discount);
                decimal.TryParse(lblTotal.Text.Trim(), NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal amount);
                decimal.TryParse(txtTotalPaid.Text.Trim(), NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal totalPaid);
                DateTime saleDate = DateTime.Now;

                int newInvoiceId;
                using (SqlCommand cmd = new SqlCommand("sp_insert_invoice", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@customerid", SqlDbType.Int).Value = customerId;
                    cmd.Parameters.Add("@empid", SqlDbType.Int).Value = empId;
                    cmd.Parameters.Add("@subtotal", SqlDbType.Decimal).Value = subTotal;
                    cmd.Parameters.Add("@discount", SqlDbType.Decimal).Value = discount;
                    cmd.Parameters.Add("@amount", SqlDbType.Decimal).Value = amount;
                    cmd.Parameters.Add("@totalpaid", SqlDbType.Decimal).Value = totalPaid;
                    cmd.Parameters.Add("@saledate", SqlDbType.DateTime).Value = saleDate;

                    if (conn.State != ConnectionState.Open)
                        conn.Open();
                    using (SqlCommand getIdCmd = new SqlCommand("SELECT ISNULL(MAX(InvoiceId), 0) FROM dbo.tblSaleInvoice", conn))
                    {
                        newInvoiceId = Convert.ToInt32(getIdCmd.ExecuteScalar());
                    }

                    object scalarResult = cmd.ExecuteScalar();
                    newInvoiceId = scalarResult != null && scalarResult != DBNull.Value
                        ? Convert.ToInt32(scalarResult)
                        : 0;
                }

                if (newInvoiceId <= 0)
                {
                    MessageBox.Show("Invoice was not created.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                InvoiceData newInvoiceData = new InvoiceData
                {
                    InvoiceId = newInvoiceId,
                    //nvoiceNumber = $"INV-{newInvoiceId:D6}",
                    CustomerId = customerId,
                    CustomerName = cboCustomer.Text,
                    CashierId = empId,
                    CashierName = cboCashier.Text,
                    SaleDate = saleDate,
                    SubTotal = subTotal,
                    Discount = discount,
                    TotalAmount = amount,
                    PaidAmount = totalPaid
                };
                var cartItems = flpProductCard.Controls.OfType<CartItem>().ToList();

                List<PurchasedItemDto> purchasedItems = cartItems.Select(x => new PurchasedItemDto
                {
                    ProductId = x.ProductId,
                    ProductName = x.ProductName,
                    Saleprice = x.SalePrice,
                    Quantity = x.Quantity
                }).ToList();
                // Opens AFTER insert succeeds with the new invoice data
                using (frmInvoice invoiceDialog = new frmInvoice(newInvoiceData, purchasedItems))
                {
                    invoiceDialog.ShowDialog(activeMain ?? (Form)this);
                }

                // Runs AFTER you close frmInvoice
                flpProductCard.Controls.Clear();
                UpdateCartState();
                RecalculateCartTotals();

                if (activeMain != null)
                {
                    activeMain.NavigateToSaleInvoice();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error : {ex.Message}", "Error...", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }

        }
    }
}
