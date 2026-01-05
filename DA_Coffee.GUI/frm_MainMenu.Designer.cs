namespace Mainmenu
{
    partial class frm_mainmenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_mainmenu));
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.NmCount = new System.Windows.Forms.NumericUpDown();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbDrink = new System.Windows.Forms.ComboBox();
            this.dgvBill = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btndeleteBILL = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnpayBill = new System.Windows.Forms.Button();
            this.btnAddBill = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuStripFile = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýTàiKhoảnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnFind = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripCustomer = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripDrinkMenu = new System.Windows.Forms.ToolStripButton();
            this.toolStripMaterial = new System.Windows.Forms.ToolStripButton();
            this.toolStripImport = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripBillHistory = new System.Windows.Forms.ToolStripButton();
            this.toolStripRevenue = new System.Windows.Forms.ToolStripButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblPrivilege = new System.Windows.Forms.Label();
            this.lblShift = new System.Windows.Forms.Label();
            this.lblStaffName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.NmCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBill)).BeginInit();
            this.panel2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(291, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 25);
            this.label3.TabIndex = 11;
            this.label3.Text = "Số Lượng:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 25);
            this.label2.TabIndex = 10;
            this.label2.Text = "Món Uống:";
            // 
            // NmCount
            // 
            this.NmCount.Location = new System.Drawing.Point(301, 93);
            this.NmCount.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.NmCount.Name = "NmCount";
            this.NmCount.Size = new System.Drawing.Size(100, 31);
            this.NmCount.TabIndex = 9;
            // 
            // cmbCategory
            // 
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(16, 92);
            this.cmbCategory.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(236, 33);
            this.cmbCategory.TabIndex = 1;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 50);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "Danh Mục:";
            // 
            // cmbDrink
            // 
            this.cmbDrink.FormattingEnabled = true;
            this.cmbDrink.Location = new System.Drawing.Point(16, 194);
            this.cmbDrink.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbDrink.Name = "cmbDrink";
            this.cmbDrink.Size = new System.Drawing.Size(369, 33);
            this.cmbDrink.TabIndex = 2;
            // 
            // dgvBill
            // 
            this.dgvBill.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBill.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBill.Location = new System.Drawing.Point(17, 455);
            this.dgvBill.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgvBill.Name = "dgvBill";
            this.dgvBill.RowHeadersWidth = 51;
            this.dgvBill.RowTemplate.Height = 24;
            this.dgvBill.Size = new System.Drawing.Size(1348, 691);
            this.dgvBill.TabIndex = 10;
            this.dgvBill.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBill_CellClick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.btndeleteBILL);
            this.panel2.Controls.Add(this.groupBox3);
            this.panel2.Controls.Add(this.btnpayBill);
            this.panel2.Controls.Add(this.btnAddBill);
            this.panel2.Location = new System.Drawing.Point(1386, 455);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(776, 530);
            this.panel2.TabIndex = 11;
            // 
            // btndeleteBILL
            // 
            this.btndeleteBILL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btndeleteBILL.Enabled = false;
            this.btndeleteBILL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btndeleteBILL.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndeleteBILL.ForeColor = System.Drawing.Color.White;
            this.btndeleteBILL.Location = new System.Drawing.Point(27, 285);
            this.btndeleteBILL.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btndeleteBILL.Name = "btndeleteBILL";
            this.btndeleteBILL.Size = new System.Drawing.Size(315, 162);
            this.btndeleteBILL.TabIndex = 2;
            this.btndeleteBILL.Text = "Xóa món";
            this.btndeleteBILL.UseVisualStyleBackColor = false;
            this.btndeleteBILL.Click += new System.EventHandler(this.btndeleteBILL_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.lblDiscount);
            this.groupBox3.Controls.Add(this.lblTotal);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Location = new System.Drawing.Point(383, 234);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(394, 293);
            this.groupBox3.TabIndex = 22;
            this.groupBox3.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 38);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(297, 46);
            this.label6.TabIndex = 20;
            this.label6.Text = "Tổng Giá Tiền:";
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscount.Location = new System.Drawing.Point(6, 209);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(292, 46);
            this.lblDiscount.TabIndex = 19;
            this.lblDiscount.Text = "Chưa Áp Dụng!";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(6, 93);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(56, 46);
            this.lblTotal.TabIndex = 21;
            this.lblTotal.Text = "...";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 153);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(279, 46);
            this.label5.TabIndex = 18;
            this.label5.Text = "Giảm Giá 5%:";
            // 
            // btnpayBill
            // 
            this.btnpayBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnpayBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnpayBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnpayBill.ForeColor = System.Drawing.Color.White;
            this.btnpayBill.Location = new System.Drawing.Point(457, 41);
            this.btnpayBill.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnpayBill.Name = "btnpayBill";
            this.btnpayBill.Size = new System.Drawing.Size(315, 156);
            this.btnpayBill.TabIndex = 1;
            this.btnpayBill.Text = "Thanh Toán";
            this.btnpayBill.UseVisualStyleBackColor = false;
            this.btnpayBill.Click += new System.EventHandler(this.btnpayBill_Click);
            // 
            // btnAddBill
            // 
            this.btnAddBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnAddBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBill.ForeColor = System.Drawing.Color.White;
            this.btnAddBill.Location = new System.Drawing.Point(27, 41);
            this.btnAddBill.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnAddBill.Name = "btnAddBill";
            this.btnAddBill.Size = new System.Drawing.Size(315, 156);
            this.btnAddBill.TabIndex = 0;
            this.btnAddBill.Text = "Thêm Món";
            this.btnAddBill.UseVisualStyleBackColor = false;
            this.btnAddBill.Click += new System.EventHandler(this.btnAddBill_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuStripFile});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(9, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(2175, 42);
            this.menuStrip1.TabIndex = 12;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuStripFile
            // 
            this.menuStripFile.BackColor = System.Drawing.Color.Transparent;
            this.menuStripFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quảnLýTàiKhoảnToolStripMenuItem,
            this.thoátToolStripMenuItem});
            this.menuStripFile.Name = "menuStripFile";
            this.menuStripFile.Size = new System.Drawing.Size(153, 42);
            this.menuStripFile.Text = "Chức Năng";
            // 
            // quảnLýTàiKhoảnToolStripMenuItem
            // 
            this.quảnLýTàiKhoảnToolStripMenuItem.Name = "quảnLýTàiKhoảnToolStripMenuItem";
            this.quảnLýTàiKhoảnToolStripMenuItem.Size = new System.Drawing.Size(344, 44);
            this.quảnLýTàiKhoảnToolStripMenuItem.Text = "Quản Lý Tài Khoản";
            this.quảnLýTàiKhoảnToolStripMenuItem.Click += new System.EventHandler(this.quảnLýTàiKhoảnToolStripMenuItem_Click);
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(344, 44);
            this.thoátToolStripMenuItem.Text = "Đăng Xuất";
            this.thoátToolStripMenuItem.Click += new System.EventHandler(this.thoátToolStripMenuItem_Click);
            // 
            // btnFind
            // 
            this.btnFind.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFind.Location = new System.Drawing.Point(435, 41);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(167, 85);
            this.btnFind.TabIndex = 5;
            this.btnFind.Text = "Tìm Khách Hàng";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(23, 150);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(122, 25);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Tên Khách:";
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.Location = new System.Drawing.Point(23, 87);
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(238, 31);
            this.txtPhoneNumber.TabIndex = 3;
            // 
            // btnApply
            // 
            this.btnApply.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApply.Location = new System.Drawing.Point(435, 156);
            this.btnApply.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(166, 87);
            this.btnApply.TabIndex = 2;
            this.btnApply.Text = "Áp dụng";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 50);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(184, 25);
            this.label4.TabIndex = 1;
            this.label4.Text = "Nhập SĐT Khách:";
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripCustomer,
            this.toolStripSeparator1,
            this.toolStripDrinkMenu,
            this.toolStripMaterial,
            this.toolStripImport,
            this.toolStripSeparator2,
            this.toolStripBillHistory,
            this.toolStripRevenue});
            this.toolStrip1.Location = new System.Drawing.Point(0, 42);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(2175, 45);
            this.toolStrip1.TabIndex = 14;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripCustomer
            // 
            this.toolStripCustomer.Image = ((System.Drawing.Image)(resources.GetObject("toolStripCustomer.Image")));
            this.toolStripCustomer.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripCustomer.Margin = new System.Windows.Forms.Padding(0, 5, 5, 4);
            this.toolStripCustomer.Name = "toolStripCustomer";
            this.toolStripCustomer.Size = new System.Drawing.Size(300, 36);
            this.toolStripCustomer.Text = "Khách Hàng Thân Thiết";
            this.toolStripCustomer.Click += new System.EventHandler(this.toolStripCustomer_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 50);
            // 
            // toolStripDrinkMenu
            // 
            this.toolStripDrinkMenu.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDrinkMenu.Image")));
            this.toolStripDrinkMenu.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDrinkMenu.Margin = new System.Windows.Forms.Padding(0, 5, 5, 4);
            this.toolStripDrinkMenu.Name = "toolStripDrinkMenu";
            this.toolStripDrinkMenu.Size = new System.Drawing.Size(165, 41);
            this.toolStripDrinkMenu.Text = "Món Uống";
            this.toolStripDrinkMenu.Click += new System.EventHandler(this.toolStripDrinkMenu_Click);
            // 
            // toolStripMaterial
            // 
            this.toolStripMaterial.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMaterial.Image")));
            this.toolStripMaterial.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripMaterial.Margin = new System.Windows.Forms.Padding(0, 5, 5, 4);
            this.toolStripMaterial.Name = "toolStripMaterial";
            this.toolStripMaterial.Size = new System.Drawing.Size(235, 41);
            this.toolStripMaterial.Text = "Kho Nguyên Liệu";
            this.toolStripMaterial.Click += new System.EventHandler(this.toolStripMaterial_Click);
            // 
            // toolStripImport
            // 
            this.toolStripImport.Image = ((System.Drawing.Image)(resources.GetObject("toolStripImport.Image")));
            this.toolStripImport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripImport.Name = "toolStripImport";
            this.toolStripImport.Size = new System.Drawing.Size(172, 44);
            this.toolStripImport.Text = "Nhập Hàng";
            this.toolStripImport.Click += new System.EventHandler(this.toolStripImport_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 50);
            // 
            // toolStripBillHistory
            // 
            this.toolStripBillHistory.Image = ((System.Drawing.Image)(resources.GetObject("toolStripBillHistory.Image")));
            this.toolStripBillHistory.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripBillHistory.Margin = new System.Windows.Forms.Padding(0, 5, 5, 4);
            this.toolStripBillHistory.Name = "toolStripBillHistory";
            this.toolStripBillHistory.Size = new System.Drawing.Size(237, 41);
            this.toolStripBillHistory.Text = "Lịch Sử Bán Hàng";
            this.toolStripBillHistory.Click += new System.EventHandler(this.toolStripBillHistory_Click);
            // 
            // toolStripRevenue
            // 
            this.toolStripRevenue.Image = ((System.Drawing.Image)(resources.GetObject("toolStripRevenue.Image")));
            this.toolStripRevenue.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripRevenue.Name = "toolStripRevenue";
            this.toolStripRevenue.Size = new System.Drawing.Size(169, 44);
            this.toolStripRevenue.Text = "Doanh Thu";
            this.toolStripRevenue.Click += new System.EventHandler(this.toolStripRevenue_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.NmCount);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cmbDrink);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cmbCategory);
            this.groupBox1.Location = new System.Drawing.Point(17, 178);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(425, 255);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Đặt Món Uống";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox2.Controls.Add(this.txtStatus);
            this.groupBox2.Controls.Add(this.btnFind);
            this.groupBox2.Controls.Add(this.txtPhoneNumber);
            this.groupBox2.Controls.Add(this.lblName);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.btnApply);
            this.groupBox2.Location = new System.Drawing.Point(528, 178);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(608, 255);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Thông Tin Khách Hàng";
            // 
            // txtStatus
            // 
            this.txtStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStatus.Location = new System.Drawing.Point(28, 189);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.Size = new System.Drawing.Size(286, 38);
            this.txtStatus.TabIndex = 6;
            this.txtStatus.Text = "Khách Vãng Lai";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.lblPrivilege);
            this.panel1.Controls.Add(this.lblShift);
            this.panel1.Controls.Add(this.lblStaffName);
            this.panel1.Location = new System.Drawing.Point(1413, 178);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(746, 217);
            this.panel1.TabIndex = 23;
            // 
            // lblPrivilege
            // 
            this.lblPrivilege.AutoSize = true;
            this.lblPrivilege.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrivilege.ForeColor = System.Drawing.Color.Red;
            this.lblPrivilege.Location = new System.Drawing.Point(3, 156);
            this.lblPrivilege.Name = "lblPrivilege";
            this.lblPrivilege.Size = new System.Drawing.Size(172, 37);
            this.lblPrivilege.TabIndex = 2;
            this.lblPrivilege.Text = "(Chức Vụ)";
            // 
            // lblShift
            // 
            this.lblShift.AutoSize = true;
            this.lblShift.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShift.Location = new System.Drawing.Point(3, 89);
            this.lblShift.Name = "lblShift";
            this.lblShift.Size = new System.Drawing.Size(160, 37);
            this.lblShift.TabIndex = 1;
            this.lblShift.Text = "(Ca Làm)";
            // 
            // lblStaffName
            // 
            this.lblStaffName.AutoSize = true;
            this.lblStaffName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStaffName.Location = new System.Drawing.Point(3, 23);
            this.lblStaffName.Name = "lblStaffName";
            this.lblStaffName.Size = new System.Drawing.Size(269, 37);
            this.lblStaffName.TabIndex = 0;
            this.lblStaffName.Text = "(Tên Nhân Viên)";
            // 
            // frm_mainmenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(2175, 1158);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dgvBill);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frm_mainmenu";
            this.Text = "Main Menu";
            this.Load += new System.EventHandler(this.frm_mainmenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.NmCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBill)).EndInit();
            this.panel2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.NumericUpDown NmCount;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbDrink;
        private System.Windows.Forms.DataGridView dgvBill;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btndeleteBILL;
        private System.Windows.Forms.Button btnpayBill;
        private System.Windows.Forms.Button btnAddBill;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuStripFile;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripCustomer;
        private System.Windows.Forms.ToolStripButton toolStripMaterial;
        private System.Windows.Forms.ToolStripButton toolStripDrinkMenu;
        private System.Windows.Forms.ToolStripButton toolStripBillHistory;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ToolStripMenuItem quảnLýTàiKhoảnToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton toolStripRevenue;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblPrivilege;
        private System.Windows.Forms.Label lblShift;
        private System.Windows.Forms.Label lblStaffName;
        private System.Windows.Forms.ToolStripButton toolStripImport;
    }
}

