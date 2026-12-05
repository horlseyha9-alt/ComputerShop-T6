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
using System.Windows.Input;

namespace ComputerShop_Team6
{
    public partial class MainForm : Form
    {
        private string userType;
        private string username;
        Functions fn = new Functions();
        public MainForm()
        {
            InitializeComponent();
            lblShowUserName.Text = UserDetail.UserName;
            lblShowUserType.Text = UserDetail.UserType;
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
            OpenForm(new frmDashboard());
            SetActiveButton(btnDashboard);
            timer1.Start();
            // Display Username and UserType on the StatusStrip / Labels
           

            // Apply role permissions
            //ApplyPermission(userType);
            MainForm uc_mainform = new MainForm();
            //AddUserControl(uc_mainform);
            if (UserDetail.UserType == "Stock")
            {
                btnSale.Visible = false;
                btnInvoice.Visible = false;
                btnCustomer.Visible = false;
                btnEmployee.Visible = false;
                btnUser.Visible = false;
            }
            else if (UserDetail.UserType == "Sale")
            {
                btnProduct.Visible = false;
                btnCategory.Visible = false;
                btnStock.Visible = false;
                btnSupplier.Visible = false;
                btnEmployee.Visible = false;
                btnUser.Visible = false;
            }

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            //this.Hide();
            frmLogin mylogin = new frmLogin();
            mylogin.Show();
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblShowDataTime.Text = DateTime.Now.ToString("F");
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            OpenForm(new frmDashboard());
            SetActiveButton(btnDashboard);
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            OpenForm(new frm_employee());
            SetActiveButton(btnEmployee);
        }
    }
}
