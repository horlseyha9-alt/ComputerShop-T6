using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShop_Team6
{
    public partial class CartItem : UserControl
    {
        public event EventHandler QuantityChanged;
        public event EventHandler RemoveClicked;

        public int ProductId { get; set; }
        public string ProductName { get; private set; }
        public decimal SalePrice { get; private set; }
        public int MaxStock { get; set; } = int.MaxValue;
        public CartItem()
        {
            InitializeComponent();
            WireButtons();
        }
        private int _qty = 1;
        public int Quantity
        {
            get => _qty;
            set
            {
                _qty = Math.Max(1, value);
                UpdateDisplay();
            }
        }

        public decimal LineTotal => SalePrice * Quantity;

     

        public void SetProduct(int productId, string name, decimal price, int qty = 1, int maxStock = int.MaxValue)
        {
            ProductId = productId;
            ProductName = name;
            SalePrice = price;
            MaxStock = maxStock;
            Quantity = qty;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            // Rename these labels if yours have different names in CartItem.cs [Design]
            lblProductname.Text = ProductName;
            lblProductprice.Text = LineTotal.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
            lblQty.Text = Quantity.ToString();
        }

        private void WireButtons()
        {
            // Rename btnMinus, btnPlus, btnDelete to match your CartItem Designer names
            btnMinus.Click -= BtnMinus_Click;
            btnMinus.Click += BtnMinus_Click;

            btnPlus.Click -= BtnPlus_Click;
            btnPlus.Click += BtnPlus_Click;

            btnDelete.Click -= BtnDelete_Click;
            btnDelete.Click += BtnDelete_Click;
        }

        private void BtnMinus_Click(object sender, EventArgs e)
        {
            if (Quantity > 1)
            {
                Quantity--;
                UpdateDisplay();
                QuantityChanged?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                // If Qty is 1 and user clicks "-", remove the item
                RemoveClicked?.Invoke(this, EventArgs.Empty);
            }
        }

        private void BtnPlus_Click(object sender, EventArgs e)
        {
            if (Quantity < MaxStock)
            {
                Quantity++;
                UpdateDisplay();
                QuantityChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            RemoveClicked?.Invoke(this, EventArgs.Empty);
            UpdateDisplay();
        }

        private void CartItem_Load(object sender, EventArgs e)
        {

        }
    }
}
