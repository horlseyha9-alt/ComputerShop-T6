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
    public partial class InvoiceItemRow : UserControl
    {
        public InvoiceItemRow()
        {
            InitializeComponent();
        }
        public void SetItem(string itemName, int qty, decimal salePrice)
        {
            decimal amount = qty * salePrice;

            lblProductname.Text = itemName;
            lblQty.Text = qty.ToString();
            lblPrice.Text = salePrice.ToString("C2");
            lblAmount.Text = amount.ToString("C2");
        }
        private void InvoiceItemRow_Load(object sender, EventArgs e)
        {

        }
    }
}
