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
    public partial class frmCategory : Form
    {
        Functions fn = new Functions();
       // MainForm main = new MainForm();
        public frmCategory()
        {
            InitializeComponent();
        }
        private void ApplyModernFormTheme()
        {
            this.BackColor = Color.FromArgb(243, 244, 246); // #F3F4F6 light canvas

            fn.ApplyModernLabels(this);
            fn.ApplyModernInputs(this);
            fn.ApplyModernDgvStyle(dgvCategory);

            StyleActionButton(btnAddUpdate, Color.FromArgb(0, 102, 204));      // Blue: Add New
            StyleActionButton(btnUpdate, Color.FromArgb(16, 185, 129));  // Green: Update
            StyleActionButton(btnDeleteClear, Color.FromArgb(239, 68, 68));   // Red: Delete
           // StyleActionButton(btnBrowe, Color.FromArgb(239, 246, 255), Color.FromArgb(0, 102, 204));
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
            btn.Dock = DockStyle.None;
        }
        private void frmCategory_Load(object sender, EventArgs e)
        {
            LoadDataToGrid();
            ClearFields();
            ApplyModernFormTheme();
          

        }
        private void LoadDataToGrid()
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetSqlConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT CategoryID, CategoryName, Available FROM tblcategory", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCategory.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void GenerateAutoID()
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetSqlConnection())
                {
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(CategoryID), 0) + 1 FROM tblcategory", conn);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    txtCategoryID.Text = result.ToString();
                    txtCategoryID.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearFields()
        {
            txtCategoryID.Clear();
            txtCategoryName.Clear();
            chkAvailable.Checked = false;

            btnAddUpdate.Text = "Add New";
            btnDeleteClear.Text = "Delete";

            txtCategoryName.Enabled = false;
            chkAvailable.Enabled = false;
        }

        private void btnAddUpdate_Click(object sender, EventArgs e)
        {
            if (btnAddUpdate.Text == "Add New")
            {
                GenerateAutoID();
                txtCategoryName.Clear();
                chkAvailable.Checked = true;

                txtCategoryName.Enabled = true;
                chkAvailable.Enabled = true;
                txtCategoryName.Focus();

                btnAddUpdate.Text = "Insert";
                btnDeleteClear.Text = "Clear";
            }
            else if (btnAddUpdate.Text == "Insert")
            {
                if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
                {
                    MessageBox.Show("Please enter Category Name!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCategoryName.Focus();
                    return;
                }

                // If checked -> 1, if not checked -> 0
                int availableValue = chkAvailable.Checked ? 1 : 0;

                try
                {
                    using (SqlConnection conn = DbConnection.GetSqlConnection())
                    {
                        SqlCommand cmd = new SqlCommand("sp_InsertCategory", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CategoryName", txtCategoryName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Available", availableValue);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Category inserted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadDataToGrid();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inserting category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDeleteClear_Click(object sender, EventArgs e)
        {
            if (btnDeleteClear.Text == "Clear")
            {
                ClearFields();
                MessageBox.Show("Form cleared successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (btnDeleteClear.Text == "Delete")
            {
                if (string.IsNullOrWhiteSpace(txtCategoryID.Text))
                {
                    MessageBox.Show("Please select a category from the grid to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Are you sure you want to delete this category?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = DbConnection.GetSqlConnection())
                        {
                            SqlCommand cmd = new SqlCommand("sp_DeleteCategory", conn);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@CategoryID", Convert.ToInt32(txtCategoryID.Text));

                            conn.Open();
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Category deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        LoadDataToGrid();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryID.Text))
            {
                MessageBox.Show("Please select a category from the grid to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Category Name cannot be empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                return;
            }

            int availableValue = chkAvailable.Checked ? 1 : 0;

            try
            {
                using (SqlConnection conn = DbConnection.GetSqlConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_UpdateCategory", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CategoryID", Convert.ToInt32(txtCategoryID.Text));
                    cmd.Parameters.AddWithValue("@CategoryName", txtCategoryName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Available", availableValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Category updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDataToGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCategory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategory.Rows[e.RowIndex];
                txtCategoryID.Text = row.Cells["CategoryID"].Value.ToString();
                txtCategoryName.Text = row.Cells["CategoryName"].Value.ToString();

                if (row.Cells["Available"].Value != DBNull.Value)
                {
                    int available = Convert.ToInt32(row.Cells["Available"].Value);
                    chkAvailable.Checked = (available == 1);
                }
                else
                {
                    chkAvailable.Checked = false;
                }

                txtCategoryName.Enabled = true;
                chkAvailable.Enabled = true;
            }
        }
    }
}
