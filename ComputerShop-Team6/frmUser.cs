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
    public partial class frmUser : Form
    {
        SqlConnection conn = DbConnection.GetSqlConnection();
        public frmUser()
        {
            InitializeComponent();
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            txtUserID.Enabled = false;
            ShowUser();
        }
        private void ShowUser()
        {
            SqlCommand cmd = new SqlCommand("sp_show_User", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();

            adapter.Fill(ds, "User");
            dgUser.DataSource = ds.Tables["User"];
            dgUser.ClearSelection();
        }
        private void ClearText()
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Clear();
                }
            }
        }
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            if(btnAddNew.Text == "Add New")
            {
                btnAddNew.Text = "Save";
                btnUpdate.Enabled = false;
                btnDelete.Text = "Cancel";
                ClearText();
            }
            else
            {
                if (string.IsNullOrEmpty(txtUserName.Text))
                {
                    MessageBox.Show("Please enter User Name!", "Required User Name", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtUserName.Focus();
                }
                else if (string.IsNullOrEmpty(txtPassword.Text))
                {
                    MessageBox.Show("Please enter Password!", "Required Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPassword.Focus();
                }
                else if (string.IsNullOrEmpty(cbRole.Text))
                {
                    MessageBox.Show("Please enter UserType!", "Required UserType", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cbRole.Focus();
                }
                else
                {
                    try
                    {
                        // create command object
                        SqlCommand cmd = new SqlCommand("sp_insert_User", conn);
                        cmd.CommandType = CommandType.StoredProcedure;

                        //set values for paramaters of stored porcedure
                        cmd.Parameters.AddWithValue("@Username", txtUserName.Text);
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@Role", cbRole.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        cmd.Dispose();
                        ShowUser();

                       btnAddNew.Text = "Add New";
                        btnUpdate.Enabled = true;
                        btnDelete.Text = "Delete";

                        MessageBox.Show("User added successfully!", "User Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error:  " + ex.Message, "Errors..", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                    finally
                    {
                        conn.Close();
                        ClearText();
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgUser.SelectedRows.Count > 0)
            {
                if (string.IsNullOrEmpty(txtUserName.Text))
                {
                    MessageBox.Show("Please enter User Name!", "Required User Name", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtUserName.Focus();
                }
                else if (string.IsNullOrEmpty(txtPassword.Text))
                {
                    MessageBox.Show("Please enter Password!", "Required Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPassword.Focus();
                }
                else if (string.IsNullOrEmpty(cbRole.Text))
                {
                    MessageBox.Show("Please enter Usertype!", "Required UserType", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cbRole.Focus();
                }
                else
                {
                    try
                    {
                        // create command object
                        SqlCommand cmd = new SqlCommand("sp_update_User", conn);
                        cmd.CommandType = CommandType.StoredProcedure;

                        //set values for paramaters of stored porcedure
                        cmd.Parameters.AddWithValue("@EmpId", int.Parse(txtUserID.Text));
                        cmd.Parameters.AddWithValue("@Username", txtUserName.Text);
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@Role", cbRole.SelectedItem.ToString());

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        cmd.Dispose();
                        ShowUser();

                        MessageBox.Show("User Update successfully!", "User Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error:  " + ex.Message, "Errors..", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
        }

        private void dgUser_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridViewRow row = dgUser.Rows[e.RowIndex];
            txtUserID.Text = row.Cells[0].Value.ToString();
            txtUserName.Text = row.Cells[1].Value.ToString();
            txtPassword.Text = row.Cells[2].Value.ToString();
            cbRole.Text = row.Cells[3].Value.ToString();
        }
    }
}
