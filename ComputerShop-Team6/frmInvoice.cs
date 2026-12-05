using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShop_Team6
{
    public partial class frmInvoice : Form
    {
        private readonly frmSale.InvoiceData _invoiceData;
        private readonly List<PurchasedItemDto> _purchasedItems;
        public frmInvoice()
        {
            InitializeComponent();
        }
        public frmInvoice(frmSale.InvoiceData data, List<PurchasedItemDto> items) : this()
        {
            _invoiceData = data;
            LoadInvoiceData();
            _purchasedItems = items ?? new List<PurchasedItemDto>();
        }
        public class InvoiceLineItem
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public string Sku { get; set; }
            public int Qty { get; set; }
            public decimal Price { get; set; }
            public decimal Amount => Qty * Price;
        }

        public class InvoiceData
        {
            public int InvoiceId { get; set; }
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
        private void LoadInvoiceData()
        {
            if (_invoiceData == null) return;

            lblInvoiceId.Text = _invoiceData.InvoiceId.ToString();
            lblCustomerName.Text = _invoiceData.CustomerName;
            lblCashiename.Text = _invoiceData.CashierName;
            lblDate.Text = _invoiceData.SaleDate.ToString("dd/MM/yyyy HH:mm");

            lblSubTotal.Text = _invoiceData.SubTotal.ToString("C2");
            lblDiscount.Text = "-" + _invoiceData.Discount.ToString("C2");
            lblTotal.Text = _invoiceData.TotalAmount.ToString("C2");
            lblPaid.Text = _invoiceData.PaidAmount.ToString("C2");
        }
        private void LoadPurchasedItems(List<PurchasedItemDto> items)
        {
            flpItemList.Controls.Clear();
            if (items == null || items.Count == 0) return;

            int rowWidth = Math.Max(200, flpItemList.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 6);

            foreach (var item in items)
            {
                var row = new InvoiceItemRow
                {
                    Width = rowWidth,
                    Margin = new Padding(0, 0, 0, 4)
                };

                row.SetItem(item.ProductName, item.Quantity, item.Saleprice);
                flpItemList.Controls.Add(row);
            }

            flpItemList.PerformLayout();
        }
        Functions fn = new Functions();
        private void ApplyModernFormTheme()
        {
            this.BackColor = Color.FromArgb(243, 244, 246); // #F3F4F6 light canvas

            fn.ApplyModernLabels(this);
            fn.ApplyModernInputs(this);
            //fn.ApplyModernDgvStyle(dgviewProduct);

            //StyleActionButton(btnAddNew, Color.FromArgb(0, 102, 204));      // Blue: Add New
            //StyleActionButton(btnUpdate, Color.FromArgb(16, 185, 129));  // Green: Update
            //StyleActionButton(btnDelete, Color.FromArgb(239, 68, 68));   // Red: Delete
            //StyleActionButton(btnBrowe, Color.FromArgb(239, 246, 255), Color.FromArgb(0, 102, 204));
        }
        //private void StyleActionButton(Button btn, Color backColor, Color? foreColor = null)
        //{
        //    if (btn == null) return;

        //    btn.FlatStyle = FlatStyle.Flat;
        //    btn.FlatAppearance.BorderSize = 0;
        //    btn.BackColor = backColor;
        //    btn.ForeColor = foreColor ?? Color.White;
        //    btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        //    btn.Cursor = Cursors.Hand;
        //}
        private void frmInvoice_Load(object sender, EventArgs e)
        {
            LoadPurchasedItems(_purchasedItems);
            ApplyModernFormTheme();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
