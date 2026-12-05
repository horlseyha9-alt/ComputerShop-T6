namespace ComputerShop_Team6
{
    partial class frmSaleInvoice
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgviewInovice = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgviewInovice)).BeginInit();
            this.SuspendLayout();
            // 
            // dgviewInovice
            // 
            this.dgviewInovice.AllowUserToAddRows = false;
            this.dgviewInovice.AllowUserToDeleteRows = false;
            this.dgviewInovice.AllowUserToResizeColumns = false;
            this.dgviewInovice.AllowUserToResizeRows = false;
            this.dgviewInovice.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgviewInovice.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgviewInovice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgviewInovice.Location = new System.Drawing.Point(12, 12);
            this.dgviewInovice.Name = "dgviewInovice";
            this.dgviewInovice.ReadOnly = true;
            this.dgviewInovice.RowHeadersWidth = 51;
            this.dgviewInovice.RowTemplate.Height = 24;
            this.dgviewInovice.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgviewInovice.Size = new System.Drawing.Size(1072, 652);
            this.dgviewInovice.TabIndex = 52;
            // 
            // frmSaleInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1096, 676);
            this.Controls.Add(this.dgviewInovice);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSaleInvoice";
            this.Text = "frmSaleInvoice";
            this.Load += new System.EventHandler(this.frmSaleInvoice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgviewInovice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgviewInovice;
    }
}