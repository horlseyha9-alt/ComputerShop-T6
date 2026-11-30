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
    public partial class frmSaleDetail : Form
    {
        public frmSaleDetail()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            frmSaleDetail sd = new frmSaleDetail();
            sd.FormClosed += (s, args) => this.Close();
        }
    }
}
