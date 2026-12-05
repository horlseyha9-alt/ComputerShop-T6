using FontAwesome.Sharp;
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
    public partial class MainForm : Form
    {
        Functions fn = new Functions();
        public MainForm()
        {
            InitializeComponent();
        }
        
       public void OpenForm(Form frm)
        {
            panelShow.Controls.Clear();
            frm.TopLevel = false;
            frm.Dock = DockStyle.Fill;
            panelShow.Controls.Add(frm);
            frm.Show();
        }
        public void SetActiveButton(IconButton btn)
        {
            foreach (Control ctrl in panelLeft.Controls)
            {
                if (ctrl is IconButton btnAll)
                {
                    btnAll.BackColor = Color.White;
                    btnAll.ForeColor = Color.FromArgb(0,102,204);
                    btnAll.IconColor = Color.FromArgb(0,102,204);
                }
                btn.BackColor = Color.FromArgb(0,102,204);
                btn.ForeColor = Color.White;
                btn.IconColor = Color.White;
            }
        }
        private void btnSale_Click(object sender, EventArgs e)
        {
            OpenForm(new frmSale());
            SetActiveButton(btnSale);
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            OpenForm(new frmProduct());
            SetActiveButton(btnProduct);
        }
        public void NavigateToSaleInvoice()
        {
            btnInvoice.PerformClick();
        }
        public void btnInvoice_Click(object sender, EventArgs e)
        {
            
            OpenForm(new frmSaleInvoice());
            SetActiveButton(btnInvoice);
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            OpenForm(new frmCategory());
            SetActiveButton(btnCategory);
           
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            OpenForm(new frmStockIn());
            SetActiveButton(btnStock);
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmSupplier());
            SetActiveButton(btnSupplier);
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            OpenForm(new frmCustomer());
            SetActiveButton(btnCustomer);
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            OpenForm(new frmUser());
            SetActiveButton(btnUser);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            View.frmLogin mylogin = new View.frmLogin();
            mylogin.Show();

        }
    }
}
