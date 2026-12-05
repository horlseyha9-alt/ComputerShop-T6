using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShop_Team6
{
    internal class Functions
    {
        //Enable Text And Combobox
        public void EnableAllTextAndCombobox(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox || control is ComboBox || control is DateTimePicker)
                {
                    control.Enabled = true;
                }
                if (control.HasChildren)
                {
                    EnableAllTextAndCombobox(control);
                }
            }
        }
        //Disable Text And Combobox
        public void DisableAllTextAndCombobox(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox || control is ComboBox || control is DateTimePicker)
                {
                    control.Enabled = false;
                }
                if (control.HasChildren)
                {
                    DisableAllTextAndCombobox(control);
                }
            }
        }
        //Clear Data
        public void ClearField(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox textBox )
                {
                    textBox.Clear();
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (control is DateTimePicker dateTimePicker)
                {
                    dateTimePicker.Value = DateTime.Now;
                }
                else if (control is NumericUpDown numericUpDown)
                {
                    numericUpDown.Value = 0;
                }
            }
        }
        //Modern Label
        public void ApplyModernLabels(Control parent)
        {
            if (parent == null) return;

            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    lbl.ForeColor = Color.FromArgb(55, 65, 81); // #374151 crisp slate label
                    lbl.BackColor = Color.Transparent;
                }

                if (ctrl.HasChildren)
                {
                    ApplyModernLabels(ctrl);
                }
            }
        }
        //Modern textbox
        public void ApplyModernInputs(Control parent)
        {
            if (parent == null) return;

            Color borderNormal = Color.FromArgb(209, 213, 219); // #D1D5DB
            Color borderFocus = Color.FromArgb(0, 102, 204);    // #0066CC
            Color textColor = Color.FromArgb(17, 24, 39);       // #111827

            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox tb)
                {
                    tb.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                    tb.ForeColor = textColor;
                    tb.BackColor = Color.White;
                    tb.BorderStyle = BorderStyle.FixedSingle;

                    // Remove duplicate handlers before attaching
                    tb.Enter -= Input_Enter;
                    tb.Leave -= Input_Leave;
                    tb.Enter += Input_Enter;
                    tb.Leave += Input_Leave;
                    tb.Tag = borderNormal;
                }
                else if (ctrl is ComboBox cb)
                {
                    cb.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                    cb.ForeColor = textColor;
                    cb.BackColor = Color.White;
                    cb.FlatStyle = FlatStyle.Flat;
                }

                if (ctrl.HasChildren)
                {
                    ApplyModernInputs(ctrl);
                }
            }
        }

        private void Input_Enter(object sender, EventArgs e)
        {
            if (sender is Control c)
            {
                c.BackColor = Color.FromArgb(248, 250, 252);
                c.Tag = Color.FromArgb(0, 102, 204);
                c.Parent?.Invalidate(new Rectangle(c.Location.X - 1, c.Location.Y - 1, c.Width + 2, c.Height + 2));
            }
        }

        private void Input_Leave(object sender, EventArgs e)
        {
            if (sender is Control c)
            {
                c.BackColor = Color.White;
                c.Tag = Color.FromArgb(209, 213, 219);
                c.Parent?.Invalidate(new Rectangle(c.Location.X - 1, c.Location.Y - 1, c.Width + 2, c.Height + 2));
            }
        }
        //Modern Datadrigview
        public void ApplyModernDgvStyle(DataGridView dgv)
        {
            if (dgv == null) return;

            // 1. Base & Border Reset
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(229, 231, 235); // #E5E7EB subtle row line
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;

            // 2. Selection & Interaction Behavior
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 3. Column Header Styling
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 42;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251); // #F9FAFB
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(55, 65, 81);    // #374151
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(55, 65, 81);

            // 4. Row & Cell Styling
            dgv.RowTemplate.Height = 40;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39); // #111827
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgv.DefaultCellStyle.Padding = new Padding(12, 0, 12, 0);

            // 5. Crisp Light Selection Highlight (#EFF6FF fill + #0066CC text)
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255); // #EFF6FF
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 102, 204);   // #0066CC

            // 6. Subtle Zebra Striping
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 102, 204);
        }
        //Responsive
        
    }
}
