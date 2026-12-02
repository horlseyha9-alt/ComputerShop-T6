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
        Functions fn = new Functions();
        public frmUser()
        {
            InitializeComponent();
        }
        private void ApplyModernFormTheme()
        {
            this.BackColor = Color.FromArgb(243, 244, 246); // #F3F4F6 light canvas

            fn.ApplyModernLabels(this);
            fn.ApplyModernInputs(this);
            fn.ApplyModernDgvStyle(dgUser);

            StyleActionButton(btnAddNew, Color.FromArgb(0, 102, 204));      // Blue: Add New
            StyleActionButton(btnUpdate, Color.FromArgb(16, 185, 129));  // Green: Update
            StyleActionButton(btnDelete, Color.FromArgb(239, 68, 68));   // Red: Delete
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
        private void frmUser_Load(object sender, EventArgs e)
        {
            txtUserID.Enabled = false;
            ShowUser();
            ApplyModernFormTheme();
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
