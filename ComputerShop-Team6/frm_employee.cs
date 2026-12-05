using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Windows.Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ComputerShop_Team6
{
    public partial class frm_employee : Form
    {
        public frm_employee()
        {
            InitializeComponent();
        }
        Functions myfunction = new Functions();
        SqlConnection conn = DbConnection.GetSqlConnection();
        private void frm_employee_Load(object sender, EventArgs e)
        {
            myfunction.DisableAllTextAndCombobox(this);
            btndelete.Enabled = false;
            btnupdate.Enabled = false;
            btnbrowe.Enabled = false;
            ShowEmployee(1);
            var photocolumn = (DataGridViewImageColumn)dgemployee.Columns["Photo"];
            photocolumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dgemployee.ContextMenuStrip = null;
            ckstatus.Checked = true;
            ApplyModernFormTheme();
        }
        private void ApplyModernFormTheme()
        {
            this.BackColor = Color.FromArgb(243, 244, 246); // #F3F4F6 light canvas

            myfunction.ApplyModernLabels(this);
            myfunction.ApplyModernInputs(this);
            myfunction.ApplyModernDgvStyle(dgemployee);

            StyleActionButton(btnaddnew, Color.FromArgb(0, 102, 204));      // Blue: Add New
            StyleActionButton(btnupdate, Color.FromArgb(16, 185, 129));  // Green: Update
            StyleActionButton(btndelete, Color.FromArgb(239, 68, 68));   // Red: Delete
            StyleActionButton(btnbrowe, Color.FromArgb(239, 246, 255), Color.FromArgb(0, 102, 204));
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
        private void txtphonenumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialogemployee.Filter = "Image File | *.png; *.jpg; *.jpeg; *.bmp;";
            openFileDialogemployee.FilterIndex = 4;
            openFileDialogemployee.FileName = "";
            if (openFileDialogemployee.ShowDialog() == DialogResult.OK)
            {
                pbemployee.Image = Image.FromFile(openFileDialogemployee.FileName);
            }
        }
        private void ShowEmployee(int Status)
        {
            SqlCommand cmd = new SqlCommand("sp_show_emp", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@status", Status);
            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            ad.Fill(ds, "tblEmployee");
            dgemployee.DataSource = ds.Tables["tblEmployee"];
            dgemployee.Columns[9].Visible = false;
            dgemployee.RowHeadersVisible = false;
            dgemployee.ClearSelection();

        }
        private void btnaddnew_Click(object sender, EventArgs e)
        {
            if (btnaddnew.Text == "Add New")
            {
                myfunction.EnableAllTextAndCombobox(this);
                dgemployee.ClearSelection();
                btnaddnew.Text = "Save";
                btndelete.Enabled = true;
                btndelete.Text = "Cancel";
                txtemployeeid.Enabled = false;
                btnbrowe.Enabled = true;
                ckstatus.Enabled = true;
            }
            else if (btnaddnew.Text == "Cancel")
            {
                myfunction.ClearField(this);
                myfunction.DisableAllTextAndCombobox(this);
                btndelete.Text = "Delete";
                btnbrowe.Enabled = false;
                btnaddnew.Text = "Add New";
                ckstatus.Enabled = false;
                btndelete.Enabled = false;
                btnupdate.Enabled = false;
                pbemployee.Image = Properties.Resources.Image_Upload_Icon_Photo_Upload_Icon__Photo_Icons__Upload_Icons__Object_PNG_and_Vector_with_Transparent_Background_for_Free_Download;
            }
            else
            {
                try
                {
                    MemoryStream stream = new MemoryStream();
                    pbemployee.Image.Save(stream, pbemployee.Image.RawFormat);
                    // Create Command Object
                    SqlCommand cmd = new SqlCommand("InsertEmployees", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    // Set Value For Paramaters of Stored Procedure
                    cmd.Parameters.AddWithValue("@employname", txtemployeename.Text);
                    cmd.Parameters.AddWithValue("@gender", cbgender.Text);
                    cmd.Parameters.AddWithValue("@dob", dtdob.Value);
                    cmd.Parameters.AddWithValue("@pob", txtpob.Text);
                    cmd.Parameters.AddWithValue("@address", txtaddress.Text);
                    cmd.Parameters.AddWithValue("@phone", txtphone.Text);
                    cmd.Parameters.AddWithValue("@hiredate", dthiredate.Value);
                    cmd.Parameters.AddWithValue("@photo", stream.ToArray());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    btnaddnew.Text = "Add New";
                    MessageBox.Show("Emplyee Has Been Inserted.", "Insert Employee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    myfunction.ClearField(this);
                    myfunction.DisableAllTextAndCombobox(this);
                    btnbrowe.Enabled = false;
                    btndelete.Text = "Delete";
                    ShowEmployee(1);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Errors....", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (btndelete.Text == "Cancel")
            {
                myfunction.ClearField(this);
                myfunction.DisableAllTextAndCombobox(this);

                btnaddnew.Text = "Add New";
                btndelete.Text = "Delete";

                btnbrowe.Enabled = false;
                btndelete.Enabled = false;
                btnupdate.Enabled = false;
                ckstatus.Enabled = true;
                dgemployee.ClearSelection();

                pbemployee.Image =
                    Properties.Resources.Image_Upload_Icon_Photo_Upload_Icon__Photo_Icons__Upload_Icons__Object_PNG_and_Vector_with_Transparent_Background_for_Free_Download;

                return;
            }

            // Check selected Item
            if (string.IsNullOrWhiteSpace(txtemployeeid.Text))
            {
                MessageBox.Show("Please select an Employee first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Do you want to delete this Employee?",
                "Delete Employee",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlCommand cmd =
                    new SqlCommand("DeleteEmployees", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@employid", SqlDbType.Int).Value = Convert.ToInt32(txtemployeeid.Text);

                    conn.Open();
                    int affectedRows = cmd.ExecuteNonQuery();

                    if (affectedRows > 0)
                    {
                        MessageBox.Show("Employee deleted successfully!", "Delete Employee");

                        myfunction.ClearField(this);
                        myfunction.DisableAllTextAndCombobox(this);

                        btnaddnew.Text = "Add New";
                        btndelete.Text = "Delete";

                        btnbrowe.Enabled = false;
                        btndelete.Enabled = false;
                        btnupdate.Enabled = false;
                        ckstatus.Enabled = false;
                        ShowEmployee(ckstatus.Checked ? 1 : 0);
                        ShowEmployee(1);
                    }
                    else
                    {
                        MessageBox.Show("Employee not found.");
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot delete this Employee.\n" + ex.Message, "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtemployeeid.Text))
            {
                MessageBox.Show("Please select an Employee first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtemployeename.Text))
            {
                MessageBox.Show("Please enter Employee Name.");
                return;
            }

            try
            {
                byte[] imageData = null;

                if (pbemployee.Image != null)
                {
                    using (MemoryStream ms = new MemoryStream())
                    using (Bitmap bmp = new Bitmap(pbemployee.Image))
                    {
                        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        imageData = ms.ToArray();
                    }
                }

                using (SqlCommand cmd = new SqlCommand("UpdateEmployees", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@empid", Convert.ToInt32(txtemployeeid.Text));
                    cmd.Parameters.AddWithValue("@employname", txtemployeename.Text.Trim());
                    cmd.Parameters.AddWithValue("@gender", cbgender.Text.Trim());
                    cmd.Parameters.AddWithValue("@dob", dtdob.Value);
                    cmd.Parameters.AddWithValue("@pob", txtpob.Text.Trim());
                    cmd.Parameters.AddWithValue("@address", txtaddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", txtphone.Text.Trim());
                    cmd.Parameters.AddWithValue("@hiredate", dthiredate.Value);
                    cmd.Parameters.AddWithValue("@photo", (object)imageData ?? DBNull.Value);
                    pbemployee.Image = Properties.Resources.Image_Upload_Icon_Photo_Upload_Icon__Photo_Icons__Upload_Icons__Object_PNG_and_Vector_with_Transparent_Background_for_Free_Download;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                myfunction.ClearField(this);
                myfunction.DisableAllTextAndCombobox(this);
                btnaddnew.Text = "Add New";
                btndelete.Enabled = false;
                btnupdate.Enabled = false;
                MessageBox.Show("Employee updated successfully!", "Update Employee.", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ShowEmployee(ckstatus.Checked ? 1 : 0);
                ShowEmployee(1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void dgemployee_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                myfunction.EnableAllTextAndCombobox(this);
                btnaddnew.Text = "Cancel";
                btnbrowe.Enabled = true;
                btnupdate.Enabled = true;
                btndelete.Enabled=true;
                DataGridViewRow row = dgemployee.Rows[e.RowIndex];
                txtemployeeid.Text = row.Cells[0].Value.ToString();
                txtemployeename.Text = row.Cells[1].Value.ToString();
                cbgender.Text = row.Cells[2].Value.ToString();
                dtdob.Text = row.Cells[3].Value.ToString();
                txtpob.Text = row.Cells[4].Value.ToString();
                txtaddress.Text = row.Cells[5].Value.ToString();
                txtphone.Text = row.Cells[6].Value.ToString();
                dthiredate.Text = row.Cells[7].Value.ToString();
                if (pbemployee.Image != null)
                {
                    pbemployee.Image.Dispose();
                    pbemployee.Image = null;
                }
                var cellValue = row.Cells[8].Value;
                if (cellValue != null && cellValue != DBNull.Value && cellValue is byte[] imageData)
                {
                    using (MemoryStream ms = new MemoryStream(imageData))
                    {
                        using (Bitmap tempImg = new Bitmap(ms))
                        {
                            pbemployee.Image = new Bitmap(tempImg);
                        }
                    }

                }
                else
                {
                    pbemployee.Image = Properties.Resources.upload__2_;

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Errors....", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void ckstatus_CheckedChanged(object sender, EventArgs e)
        {
            if (ckstatus.Checked)
            {
                ShowEmployee(1);
                ckstatus.Text = "Active";
                ckstatus.Checked = true;
                ckstatus.ForeColor = Color.Green;


            }
            else
            {
                ShowEmployee(0);
                ckstatus.Text = "Inactive";
                ckstatus.Checked = false;
                ckstatus.ForeColor = Color.Black;
            }
        }

        private void dgemployee_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
