namespace ComputerShop_Team6
{
    partial class frmDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblPageSub = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardProducts = new System.Windows.Forms.Panel();
            this.pnlBodyProducts = new System.Windows.Forms.Panel();
            this.lblBadgeProducts = new System.Windows.Forms.Label();
            this.lblSubProducts = new System.Windows.Forms.Label();
            this.lblTotalProducts = new System.Windows.Forms.Label();
            this.lblTitleProducts = new System.Windows.Forms.Label();
            this.pnlAccentProducts = new System.Windows.Forms.Panel();
            this.pnlCardCategories = new System.Windows.Forms.Panel();
            this.pnlBodyCategories = new System.Windows.Forms.Panel();
            this.lblBadgeCategories = new System.Windows.Forms.Label();
            this.lblSubCategories = new System.Windows.Forms.Label();
            this.lblTotalCategories = new System.Windows.Forms.Label();
            this.lblTitleCategories = new System.Windows.Forms.Label();
            this.pnlAccentCategories = new System.Windows.Forms.Panel();
            this.pnlCardUsers = new System.Windows.Forms.Panel();
            this.pnlBodyUsers = new System.Windows.Forms.Panel();
            this.lblBadgeUsers = new System.Windows.Forms.Label();
            this.lblSubUsers = new System.Windows.Forms.Label();
            this.lblTotalUsers = new System.Windows.Forms.Label();
            this.lblTitleUsers = new System.Windows.Forms.Label();
            this.pnlAccentUsers = new System.Windows.Forms.Panel();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.pnlChartCard = new System.Windows.Forms.Panel();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.pnlChartHeader = new System.Windows.Forms.Panel();
            this.btn7Days = new System.Windows.Forms.Button();
            this.btn30Days = new System.Windows.Forms.Button();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnFilter = new System.Windows.Forms.Button();
            this.lblChartSubtitle = new System.Windows.Forms.Label();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.pnlCardProducts.SuspendLayout();
            this.pnlBodyProducts.SuspendLayout();
            this.pnlCardCategories.SuspendLayout();
            this.pnlBodyCategories.SuspendLayout();
            this.pnlCardUsers.SuspendLayout();
            this.pnlBodyUsers.SuspendLayout();
            this.pnlChartCard.SuspendLayout();
            this.pnlChartHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.btnRefresh);
            this.pnlHeader.Controls.Add(this.lblPageSub);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(27, 25);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1306, 69);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnRefresh.Location = new System.Drawing.Point(1179, 10);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(127, 42);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblPageSub
            // 
            this.lblPageSub.AutoSize = true;
            this.lblPageSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPageSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblPageSub.Location = new System.Drawing.Point(3, 37);
            this.lblPageSub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageSub.Name = "lblPageSub";
            this.lblPageSub.Size = new System.Drawing.Size(377, 20);
            this.lblPageSub.TabIndex = 1;
            this.lblPageSub.Text = "Store summary for products, categories, users, and sales";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(232, 37);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Store Dashboard";
            // 
            // tlpCards
            // 
            this.tlpCards.ColumnCount = 3;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpCards.Controls.Add(this.pnlCardProducts, 0, 0);
            this.tlpCards.Controls.Add(this.pnlCardCategories, 1, 0);
            this.tlpCards.Controls.Add(this.pnlCardUsers, 2, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCards.Location = new System.Drawing.Point(27, 94);
            this.tlpCards.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(1306, 162);
            this.tlpCards.TabIndex = 1;
            // 
            // pnlCardProducts
            // 
            this.pnlCardProducts.BackColor = System.Drawing.Color.White;
            this.pnlCardProducts.Controls.Add(this.pnlBodyProducts);
            this.pnlCardProducts.Controls.Add(this.pnlAccentProducts);
            this.pnlCardProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardProducts.Location = new System.Drawing.Point(0, 0);
            this.pnlCardProducts.Margin = new System.Windows.Forms.Padding(0, 0, 19, 0);
            this.pnlCardProducts.Name = "pnlCardProducts";
            this.pnlCardProducts.Size = new System.Drawing.Size(416, 162);
            this.pnlCardProducts.TabIndex = 0;
            this.pnlCardProducts.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // pnlBodyProducts
            // 
            this.pnlBodyProducts.Controls.Add(this.lblBadgeProducts);
            this.pnlBodyProducts.Controls.Add(this.lblSubProducts);
            this.pnlBodyProducts.Controls.Add(this.lblTotalProducts);
            this.pnlBodyProducts.Controls.Add(this.lblTitleProducts);
            this.pnlBodyProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBodyProducts.Location = new System.Drawing.Point(8, 0);
            this.pnlBodyProducts.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBodyProducts.Name = "pnlBodyProducts";
            this.pnlBodyProducts.Size = new System.Drawing.Size(408, 162);
            this.pnlBodyProducts.TabIndex = 1;
            // 
            // lblBadgeProducts
            // 
            this.lblBadgeProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBadgeProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.lblBadgeProducts.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBadgeProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.lblBadgeProducts.Location = new System.Drawing.Point(323, 20);
            this.lblBadgeProducts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBadgeProducts.Name = "lblBadgeProducts";
            this.lblBadgeProducts.Size = new System.Drawing.Size(61, 32);
            this.lblBadgeProducts.TabIndex = 3;
            this.lblBadgeProducts.Text = "PRD";
            this.lblBadgeProducts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubProducts
            // 
            this.lblSubProducts.AutoSize = true;
            this.lblSubProducts.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSubProducts.Location = new System.Drawing.Point(24, 118);
            this.lblSubProducts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubProducts.Name = "lblSubProducts";
            this.lblSubProducts.Size = new System.Drawing.Size(143, 20);
            this.lblSubProducts.TabIndex = 2;
            this.lblSubProducts.Text = "Active items in store";
            // 
            // lblTotalProducts
            // 
            this.lblTotalProducts.AutoSize = true;
            this.lblTotalProducts.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTotalProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTotalProducts.Location = new System.Drawing.Point(19, 52);
            this.lblTotalProducts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalProducts.Name = "lblTotalProducts";
            this.lblTotalProducts.Size = new System.Drawing.Size(50, 60);
            this.lblTotalProducts.TabIndex = 1;
            this.lblTotalProducts.Text = "0";
            // 
            // lblTitleProducts
            // 
            this.lblTitleProducts.AutoSize = true;
            this.lblTitleProducts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleProducts.Location = new System.Drawing.Point(24, 22);
            this.lblTitleProducts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitleProducts.Name = "lblTitleProducts";
            this.lblTitleProducts.Size = new System.Drawing.Size(144, 21);
            this.lblTitleProducts.TabIndex = 0;
            this.lblTitleProducts.Text = "TOTAL PRODUCTS";
            // 
            // pnlAccentProducts
            // 
            this.pnlAccentProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.pnlAccentProducts.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlAccentProducts.Location = new System.Drawing.Point(0, 0);
            this.pnlAccentProducts.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlAccentProducts.Name = "pnlAccentProducts";
            this.pnlAccentProducts.Size = new System.Drawing.Size(8, 162);
            this.pnlAccentProducts.TabIndex = 0;
            // 
            // pnlCardCategories
            // 
            this.pnlCardCategories.BackColor = System.Drawing.Color.White;
            this.pnlCardCategories.Controls.Add(this.pnlBodyCategories);
            this.pnlCardCategories.Controls.Add(this.pnlAccentCategories);
            this.pnlCardCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardCategories.Location = new System.Drawing.Point(435, 0);
            this.pnlCardCategories.Margin = new System.Windows.Forms.Padding(0, 0, 19, 0);
            this.pnlCardCategories.Name = "pnlCardCategories";
            this.pnlCardCategories.Size = new System.Drawing.Size(416, 162);
            this.pnlCardCategories.TabIndex = 1;
            this.pnlCardCategories.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // pnlBodyCategories
            // 
            this.pnlBodyCategories.Controls.Add(this.lblBadgeCategories);
            this.pnlBodyCategories.Controls.Add(this.lblSubCategories);
            this.pnlBodyCategories.Controls.Add(this.lblTotalCategories);
            this.pnlBodyCategories.Controls.Add(this.lblTitleCategories);
            this.pnlBodyCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBodyCategories.Location = new System.Drawing.Point(8, 0);
            this.pnlBodyCategories.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBodyCategories.Name = "pnlBodyCategories";
            this.pnlBodyCategories.Size = new System.Drawing.Size(408, 162);
            this.pnlBodyCategories.TabIndex = 1;
            // 
            // lblBadgeCategories
            // 
            this.lblBadgeCategories.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBadgeCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.lblBadgeCategories.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBadgeCategories.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblBadgeCategories.Location = new System.Drawing.Point(323, 20);
            this.lblBadgeCategories.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBadgeCategories.Name = "lblBadgeCategories";
            this.lblBadgeCategories.Size = new System.Drawing.Size(61, 32);
            this.lblBadgeCategories.TabIndex = 3;
            this.lblBadgeCategories.Text = "CAT";
            this.lblBadgeCategories.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubCategories
            // 
            this.lblSubCategories.AutoSize = true;
            this.lblSubCategories.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubCategories.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSubCategories.Location = new System.Drawing.Point(24, 118);
            this.lblSubCategories.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubCategories.Name = "lblSubCategories";
            this.lblSubCategories.Size = new System.Drawing.Size(110, 20);
            this.lblSubCategories.TabIndex = 2;
            this.lblSubCategories.Text = "Product groups";
            // 
            // lblTotalCategories
            // 
            this.lblTotalCategories.AutoSize = true;
            this.lblTotalCategories.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTotalCategories.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTotalCategories.Location = new System.Drawing.Point(19, 52);
            this.lblTotalCategories.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalCategories.Name = "lblTotalCategories";
            this.lblTotalCategories.Size = new System.Drawing.Size(50, 60);
            this.lblTotalCategories.TabIndex = 1;
            this.lblTotalCategories.Text = "0";
            // 
            // lblTitleCategories
            // 
            this.lblTitleCategories.AutoSize = true;
            this.lblTitleCategories.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleCategories.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleCategories.Location = new System.Drawing.Point(24, 22);
            this.lblTitleCategories.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitleCategories.Name = "lblTitleCategories";
            this.lblTitleCategories.Size = new System.Drawing.Size(154, 21);
            this.lblTitleCategories.TabIndex = 0;
            this.lblTitleCategories.Text = "TOTAL CATEGORIES";
            // 
            // pnlAccentCategories
            // 
            this.pnlAccentCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.pnlAccentCategories.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlAccentCategories.Location = new System.Drawing.Point(0, 0);
            this.pnlAccentCategories.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlAccentCategories.Name = "pnlAccentCategories";
            this.pnlAccentCategories.Size = new System.Drawing.Size(8, 162);
            this.pnlAccentCategories.TabIndex = 0;
            // 
            // pnlCardUsers
            // 
            this.pnlCardUsers.BackColor = System.Drawing.Color.White;
            this.pnlCardUsers.Controls.Add(this.pnlBodyUsers);
            this.pnlCardUsers.Controls.Add(this.pnlAccentUsers);
            this.pnlCardUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardUsers.Location = new System.Drawing.Point(870, 0);
            this.pnlCardUsers.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCardUsers.Name = "pnlCardUsers";
            this.pnlCardUsers.Size = new System.Drawing.Size(436, 162);
            this.pnlCardUsers.TabIndex = 2;
            this.pnlCardUsers.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // pnlBodyUsers
            // 
            this.pnlBodyUsers.Controls.Add(this.lblBadgeUsers);
            this.pnlBodyUsers.Controls.Add(this.lblSubUsers);
            this.pnlBodyUsers.Controls.Add(this.lblTotalUsers);
            this.pnlBodyUsers.Controls.Add(this.lblTitleUsers);
            this.pnlBodyUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBodyUsers.Location = new System.Drawing.Point(8, 0);
            this.pnlBodyUsers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBodyUsers.Name = "pnlBodyUsers";
            this.pnlBodyUsers.Size = new System.Drawing.Size(428, 162);
            this.pnlBodyUsers.TabIndex = 1;
            // 
            // lblBadgeUsers
            // 
            this.lblBadgeUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBadgeUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(235)))));
            this.lblBadgeUsers.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBadgeUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.lblBadgeUsers.Location = new System.Drawing.Point(343, 20);
            this.lblBadgeUsers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBadgeUsers.Name = "lblBadgeUsers";
            this.lblBadgeUsers.Size = new System.Drawing.Size(61, 32);
            this.lblBadgeUsers.TabIndex = 3;
            this.lblBadgeUsers.Text = "USR";
            this.lblBadgeUsers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubUsers
            // 
            this.lblSubUsers.AutoSize = true;
            this.lblSubUsers.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSubUsers.Location = new System.Drawing.Point(24, 118);
            this.lblSubUsers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubUsers.Name = "lblSubUsers";
            this.lblSubUsers.Size = new System.Drawing.Size(132, 20);
            this.lblSubUsers.TabIndex = 2;
            this.lblSubUsers.Text = "Admin, Sale & Stock";
            // 
            // lblTotalUsers
            // 
            this.lblTotalUsers.AutoSize = true;
            this.lblTotalUsers.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTotalUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTotalUsers.Location = new System.Drawing.Point(19, 52);
            this.lblTotalUsers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalUsers.Name = "lblTotalUsers";
            this.lblTotalUsers.Size = new System.Drawing.Size(50, 60);
            this.lblTotalUsers.TabIndex = 1;
            this.lblTotalUsers.Text = "0";
            // 
            // lblTitleUsers
            // 
            this.lblTitleUsers.AutoSize = true;
            this.lblTitleUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleUsers.Location = new System.Drawing.Point(24, 22);
            this.lblTitleUsers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitleUsers.Name = "lblTitleUsers";
            this.lblTitleUsers.Size = new System.Drawing.Size(109, 21);
            this.lblTitleUsers.TabIndex = 0;
            this.lblTitleUsers.Text = "TOTAL USERS";
            // 
            // pnlAccentUsers
            // 
            this.pnlAccentUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.pnlAccentUsers.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlAccentUsers.Location = new System.Drawing.Point(0, 0);
            this.pnlAccentUsers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlAccentUsers.Name = "pnlAccentUsers";
            this.pnlAccentUsers.Size = new System.Drawing.Size(8, 162);
            this.pnlAccentUsers.TabIndex = 0;
            // 
            // pnlSpacer
            // 
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Location = new System.Drawing.Point(27, 256);
            this.pnlSpacer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSpacer.Name = "pnlSpacer";
            this.pnlSpacer.Size = new System.Drawing.Size(1306, 20);
            this.pnlSpacer.TabIndex = 2;
            // 
            // pnlChartCard
            // 
            this.pnlChartCard.BackColor = System.Drawing.Color.White;
            this.pnlChartCard.Controls.Add(this.pnlChart);
            this.pnlChartCard.Controls.Add(this.pnlChartHeader);
            this.pnlChartCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartCard.Location = new System.Drawing.Point(27, 276);
            this.pnlChartCard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlChartCard.Name = "pnlChartCard";
            this.pnlChartCard.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.pnlChartCard.Size = new System.Drawing.Size(1306, 487);
            this.pnlChartCard.TabIndex = 3;
            this.pnlChartCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // pnlChart
            // 
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChart.Location = new System.Drawing.Point(27, 84);
            this.pnlChart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(1252, 378);
            this.pnlChart.TabIndex = 1;
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChart_Paint);
            this.pnlChart.MouseLeave += new System.EventHandler(this.pnlChart_MouseLeave);
            this.pnlChart.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlChart_MouseMove);
            // 
            // pnlChartHeader
            // 
            this.pnlChartHeader.Controls.Add(this.btn7Days);
            this.pnlChartHeader.Controls.Add(this.btn30Days);
            this.pnlChartHeader.Controls.Add(this.lblFrom);
            this.pnlChartHeader.Controls.Add(this.dtpFrom);
            this.pnlChartHeader.Controls.Add(this.lblTo);
            this.pnlChartHeader.Controls.Add(this.dtpTo);
            this.pnlChartHeader.Controls.Add(this.btnFilter);
            this.pnlChartHeader.Controls.Add(this.lblChartSubtitle);
            this.pnlChartHeader.Controls.Add(this.lblChartTitle);
            this.pnlChartHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChartHeader.Location = new System.Drawing.Point(27, 25);
            this.pnlChartHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlChartHeader.Name = "pnlChartHeader";
            this.pnlChartHeader.Size = new System.Drawing.Size(1252, 59);
            this.pnlChartHeader.TabIndex = 0;
            // 
            // btn7Days
            // 
            this.btn7Days.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn7Days.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btn7Days.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn7Days.FlatAppearance.BorderSize = 0;
            this.btn7Days.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7Days.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btn7Days.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btn7Days.Location = new System.Drawing.Point(622, 10);
            this.btn7Days.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn7Days.Name = "btn7Days";
            this.btn7Days.Size = new System.Drawing.Size(53, 34);
            this.btn7Days.TabIndex = 2;
            this.btn7Days.Text = "7D";
            this.btn7Days.UseVisualStyleBackColor = false;
            this.btn7Days.Click += new System.EventHandler(this.btn7Days_Click);
            // 
            // btn30Days
            // 
            this.btn30Days.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn30Days.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btn30Days.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn30Days.FlatAppearance.BorderSize = 0;
            this.btn30Days.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn30Days.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btn30Days.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btn30Days.Location = new System.Drawing.Point(683, 10);
            this.btn30Days.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn30Days.Name = "btn30Days";
            this.btn30Days.Size = new System.Drawing.Size(59, 34);
            this.btn30Days.TabIndex = 3;
            this.btn30Days.Text = "30D";
            this.btn30Days.UseVisualStyleBackColor = false;
            this.btn30Days.Click += new System.EventHandler(this.btn30Days_Click);
            // 
            // lblFrom
            // 
            this.lblFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblFrom.Location = new System.Drawing.Point(758, 16);
            this.lblFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(51, 22);
            this.lblFrom.TabIndex = 4;
            this.lblFrom.Text = "From:";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(814, 12);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(139, 27);
            this.dtpFrom.TabIndex = 5;
            // 
            // lblTo
            // 
            this.lblTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTo.Location = new System.Drawing.Point(964, 16);
            this.lblTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(32, 22);
            this.lblTo.TabIndex = 6;
            this.lblTo.Text = "To:";
            // 
            // dtpTo
            // 
            this.dtpTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpTo.CustomFormat = "dd/MM/yyyy";
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(1002, 12);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(139, 27);
            this.dtpTo.TabIndex = 7;
            // 
            // btnFilter
            // 
            this.btnFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.FlatAppearance.BorderSize = 0;
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(1152, 10);
            this.btnFilter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(100, 34);
            this.btnFilter.TabIndex = 8;
            this.btnFilter.Text = "Filter";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // lblChartSubtitle
            // 
            this.lblChartSubtitle.AutoSize = true;
            this.lblChartSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblChartSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblChartSubtitle.Location = new System.Drawing.Point(0, 30);
            this.lblChartSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChartSubtitle.Name = "lblChartSubtitle";
            this.lblChartSubtitle.Size = new System.Drawing.Size(243, 20);
            this.lblChartSubtitle.TabIndex = 1;
            this.lblChartSubtitle.Text = "Hover over a bar to view daily total";
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblChartTitle.Location = new System.Drawing.Point(0, 0);
            this.lblChartTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(195, 28);
            this.lblChartTitle.TabIndex = 0;
            this.lblChartTitle.Text = "Daily Sales by Date";
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1360, 788);
            this.Controls.Add(this.pnlChartCard);
            this.Controls.Add(this.pnlSpacer);
            this.Controls.Add(this.tlpCards);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1087, 605);
            this.Name = "frmDashboard";
            this.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.Text = "frmDashboard";
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlpCards.ResumeLayout(false);
            this.pnlCardProducts.ResumeLayout(false);
            this.pnlBodyProducts.ResumeLayout(false);
            this.pnlBodyProducts.PerformLayout();
            this.pnlCardCategories.ResumeLayout(false);
            this.pnlBodyCategories.ResumeLayout(false);
            this.pnlBodyCategories.PerformLayout();
            this.pnlCardUsers.ResumeLayout(false);
            this.pnlBodyUsers.ResumeLayout(false);
            this.pnlBodyUsers.PerformLayout();
            this.pnlChartCard.ResumeLayout(false);
            this.pnlChartHeader.ResumeLayout(false);
            this.pnlChartHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblPageSub;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel pnlCardProducts;
        private System.Windows.Forms.Panel pnlAccentProducts;
        private System.Windows.Forms.Panel pnlBodyProducts;
        private System.Windows.Forms.Label lblTitleProducts;
        private System.Windows.Forms.Label lblTotalProducts;
        private System.Windows.Forms.Label lblSubProducts;
        private System.Windows.Forms.Label lblBadgeProducts;
        private System.Windows.Forms.Panel pnlCardCategories;
        private System.Windows.Forms.Panel pnlAccentCategories;
        private System.Windows.Forms.Panel pnlBodyCategories;
        private System.Windows.Forms.Label lblTitleCategories;
        private System.Windows.Forms.Label lblTotalCategories;
        private System.Windows.Forms.Label lblSubCategories;
        private System.Windows.Forms.Label lblBadgeCategories;
        private System.Windows.Forms.Panel pnlCardUsers;
        private System.Windows.Forms.Panel pnlAccentUsers;
        private System.Windows.Forms.Panel pnlBodyUsers;
        private System.Windows.Forms.Label lblTitleUsers;
        private System.Windows.Forms.Label lblTotalUsers;
        private System.Windows.Forms.Label lblSubUsers;
        private System.Windows.Forms.Label lblBadgeUsers;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.Panel pnlChartCard;
        private System.Windows.Forms.Panel pnlChartHeader;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Label lblChartSubtitle;
        private System.Windows.Forms.Button btn7Days;
        private System.Windows.Forms.Button btn30Days;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Panel pnlChart;
    }
}