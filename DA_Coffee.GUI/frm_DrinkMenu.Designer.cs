namespace Mainmenu
{
    partial class frm_DrinkMenu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvDrink = new System.Windows.Forms.DataGridView();
            this.grbRecipes = new System.Windows.Forms.GroupBox();
            this.btnDeleteMat = new System.Windows.Forms.Button();
            this.btnEditRecipes = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.txtVolume = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnOff = new System.Windows.Forms.Button();
            this.dgvRecipes = new System.Windows.Forms.DataGridView();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblCurrentDrink = new System.Windows.Forms.Label();
            this.btnAddMat = new System.Windows.Forms.Button();
            this.btnUpdateRecipes = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbMaterial = new System.Windows.Forms.ComboBox();
            this.txtDrinkName = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnDeleteDrink = new System.Windows.Forms.Button();
            this.grbDrink = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnEnableRecipes = new System.Windows.Forms.Button();
            this.btnFindDrink = new System.Windows.Forms.Button();
            this.btnAddDrink = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.chứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDrink)).BeginInit();
            this.grbRecipes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipes)).BeginInit();
            this.grbDrink.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDrink
            // 
            this.dgvDrink.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDrink.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDrink.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDrink.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDrink.Location = new System.Drawing.Point(13, 236);
            this.dgvDrink.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvDrink.Name = "dgvDrink";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDrink.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDrink.RowHeadersWidth = 51;
            this.dgvDrink.RowTemplate.Height = 24;
            this.dgvDrink.Size = new System.Drawing.Size(993, 596);
            this.dgvDrink.TabIndex = 0;
            this.dgvDrink.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDrink_CellClick);
            // 
            // grbRecipes
            // 
            this.grbRecipes.Controls.Add(this.btnDeleteMat);
            this.grbRecipes.Controls.Add(this.btnEditRecipes);
            this.grbRecipes.Controls.Add(this.label8);
            this.grbRecipes.Controls.Add(this.txtVolume);
            this.grbRecipes.Controls.Add(this.label5);
            this.grbRecipes.Controls.Add(this.btnOff);
            this.grbRecipes.Controls.Add(this.dgvRecipes);
            this.grbRecipes.Controls.Add(this.lblUnit);
            this.grbRecipes.Controls.Add(this.lblCurrentDrink);
            this.grbRecipes.Controls.Add(this.btnAddMat);
            this.grbRecipes.Controls.Add(this.btnUpdateRecipes);
            this.grbRecipes.Controls.Add(this.label6);
            this.grbRecipes.Controls.Add(this.label4);
            this.grbRecipes.Controls.Add(this.cmbMaterial);
            this.grbRecipes.Enabled = false;
            this.grbRecipes.Location = new System.Drawing.Point(1074, 68);
            this.grbRecipes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grbRecipes.Name = "grbRecipes";
            this.grbRecipes.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grbRecipes.Size = new System.Drawing.Size(996, 842);
            this.grbRecipes.TabIndex = 2;
            this.grbRecipes.TabStop = false;
            this.grbRecipes.Text = "Chi Tiết Công Thức";
            // 
            // btnDeleteMat
            // 
            this.btnDeleteMat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnDeleteMat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteMat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteMat.ForeColor = System.Drawing.Color.Transparent;
            this.btnDeleteMat.Location = new System.Drawing.Point(577, 195);
            this.btnDeleteMat.Name = "btnDeleteMat";
            this.btnDeleteMat.Size = new System.Drawing.Size(204, 86);
            this.btnDeleteMat.TabIndex = 23;
            this.btnDeleteMat.Text = "Xóa Nguyên Liệu";
            this.btnDeleteMat.UseVisualStyleBackColor = false;
            this.btnDeleteMat.Click += new System.EventHandler(this.btnDeleteMat_Click);
            // 
            // btnEditRecipes
            // 
            this.btnEditRecipes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnEditRecipes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditRecipes.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditRecipes.ForeColor = System.Drawing.Color.Transparent;
            this.btnEditRecipes.Location = new System.Drawing.Point(797, 91);
            this.btnEditRecipes.Name = "btnEditRecipes";
            this.btnEditRecipes.Size = new System.Drawing.Size(192, 86);
            this.btnEditRecipes.TabIndex = 22;
            this.btnEditRecipes.Text = "Sửa Công Thức";
            this.btnEditRecipes.UseVisualStyleBackColor = false;
            this.btnEditRecipes.Click += new System.EventHandler(this.btnEditRecipes_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(7, 99);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(182, 25);
            this.label8.TabIndex = 21;
            this.label8.Text = "Tên Nguyên Liệu:";
            // 
            // txtVolume
            // 
            this.txtVolume.Location = new System.Drawing.Point(207, 150);
            this.txtVolume.Name = "txtVolume";
            this.txtVolume.Size = new System.Drawing.Size(200, 31);
            this.txtVolume.TabIndex = 20;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 150);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 25);
            this.label5.TabIndex = 19;
            this.label5.Text = "Hàm Lượng:";
            // 
            // btnOff
            // 
            this.btnOff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOff.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOff.ForeColor = System.Drawing.Color.Transparent;
            this.btnOff.Location = new System.Drawing.Point(385, 221);
            this.btnOff.Name = "btnOff";
            this.btnOff.Size = new System.Drawing.Size(152, 60);
            this.btnOff.TabIndex = 18;
            this.btnOff.Text = "Tắt Bảng";
            this.btnOff.UseVisualStyleBackColor = false;
            this.btnOff.Click += new System.EventHandler(this.button1_Click);
            // 
            // dgvRecipes
            // 
            this.dgvRecipes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecipes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecipes.Location = new System.Drawing.Point(15, 295);
            this.dgvRecipes.MultiSelect = false;
            this.dgvRecipes.Name = "dgvRecipes";
            this.dgvRecipes.ReadOnly = true;
            this.dgvRecipes.RowHeadersWidth = 82;
            this.dgvRecipes.RowTemplate.Height = 33;
            this.dgvRecipes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecipes.Size = new System.Drawing.Size(974, 537);
            this.dgvRecipes.TabIndex = 5;
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(202, 205);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(30, 25);
            this.lblUnit.TabIndex = 17;
            this.lblUnit.Text = "...";
            // 
            // lblCurrentDrink
            // 
            this.lblCurrentDrink.AutoSize = true;
            this.lblCurrentDrink.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentDrink.Location = new System.Drawing.Point(202, 40);
            this.lblCurrentDrink.Name = "lblCurrentDrink";
            this.lblCurrentDrink.Size = new System.Drawing.Size(34, 29);
            this.lblCurrentDrink.TabIndex = 16;
            this.lblCurrentDrink.Text = "...";
            // 
            // btnAddMat
            // 
            this.btnAddMat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnAddMat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddMat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddMat.ForeColor = System.Drawing.Color.Transparent;
            this.btnAddMat.Location = new System.Drawing.Point(577, 91);
            this.btnAddMat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAddMat.Name = "btnAddMat";
            this.btnAddMat.Size = new System.Drawing.Size(204, 86);
            this.btnAddMat.TabIndex = 15;
            this.btnAddMat.Text = "Thêm Nguyên Liệu";
            this.btnAddMat.UseVisualStyleBackColor = false;
            this.btnAddMat.Click += new System.EventHandler(this.btnAddMat_Click);
            // 
            // btnUpdateRecipes
            // 
            this.btnUpdateRecipes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnUpdateRecipes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateRecipes.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateRecipes.ForeColor = System.Drawing.Color.Transparent;
            this.btnUpdateRecipes.Location = new System.Drawing.Point(797, 195);
            this.btnUpdateRecipes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnUpdateRecipes.Name = "btnUpdateRecipes";
            this.btnUpdateRecipes.Size = new System.Drawing.Size(192, 86);
            this.btnUpdateRecipes.TabIndex = 14;
            this.btnUpdateRecipes.Text = "Lưu Công Thức";
            this.btnUpdateRecipes.UseVisualStyleBackColor = false;
            this.btnUpdateRecipes.Click += new System.EventHandler(this.btnUpdateRecipes_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 205);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 25);
            this.label6.TabIndex = 9;
            this.label6.Text = "Đơn Vị:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 40);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(174, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Món Đang Chọn:";
            // 
            // cmbMaterial
            // 
            this.cmbMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaterial.FormattingEnabled = true;
            this.cmbMaterial.Items.AddRange(new object[] {
            "0",
            "50",
            "100",
            "150",
            "200"});
            this.cmbMaterial.Location = new System.Drawing.Point(207, 91);
            this.cmbMaterial.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbMaterial.Name = "cmbMaterial";
            this.cmbMaterial.Size = new System.Drawing.Size(330, 33);
            this.cmbMaterial.TabIndex = 0;
            this.cmbMaterial.SelectedIndexChanged += new System.EventHandler(this.cmbMaterial_SelectedIndexChanged);
            // 
            // txtDrinkName
            // 
            this.txtDrinkName.Location = new System.Drawing.Point(210, 40);
            this.txtDrinkName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtDrinkName.Name = "txtDrinkName";
            this.txtDrinkName.Size = new System.Drawing.Size(393, 31);
            this.txtDrinkName.TabIndex = 0;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(210, 144);
            this.txtPrice.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(217, 31);
            this.txtPrice.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 40);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "Tên";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 91);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Loại thức uống";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 144);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "Giá";
            // 
            // cmbCategory
            // 
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(210, 91);
            this.cmbCategory.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(393, 33);
            this.cmbCategory.TabIndex = 6;
            // 
            // btnDeleteDrink
            // 
            this.btnDeleteDrink.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnDeleteDrink.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteDrink.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteDrink.ForeColor = System.Drawing.Color.Transparent;
            this.btnDeleteDrink.Location = new System.Drawing.Point(627, 126);
            this.btnDeleteDrink.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDeleteDrink.Name = "btnDeleteDrink";
            this.btnDeleteDrink.Size = new System.Drawing.Size(156, 79);
            this.btnDeleteDrink.TabIndex = 8;
            this.btnDeleteDrink.Text = "Xóa Món";
            this.btnDeleteDrink.UseVisualStyleBackColor = false;
            this.btnDeleteDrink.Click += new System.EventHandler(this.btnDeleteDrink_Click);
            // 
            // grbDrink
            // 
            this.grbDrink.Controls.Add(this.btnRefresh);
            this.grbDrink.Controls.Add(this.btnEnableRecipes);
            this.grbDrink.Controls.Add(this.btnFindDrink);
            this.grbDrink.Controls.Add(this.btnAddDrink);
            this.grbDrink.Controls.Add(this.dgvDrink);
            this.grbDrink.Controls.Add(this.btnDeleteDrink);
            this.grbDrink.Controls.Add(this.cmbCategory);
            this.grbDrink.Controls.Add(this.label3);
            this.grbDrink.Controls.Add(this.label2);
            this.grbDrink.Controls.Add(this.label1);
            this.grbDrink.Controls.Add(this.txtPrice);
            this.grbDrink.Controls.Add(this.txtDrinkName);
            this.grbDrink.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbDrink.Location = new System.Drawing.Point(13, 68);
            this.grbDrink.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grbDrink.Name = "grbDrink";
            this.grbDrink.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grbDrink.Size = new System.Drawing.Size(1014, 842);
            this.grbDrink.TabIndex = 1;
            this.grbDrink.TabStop = false;
            this.grbDrink.Text = "Thông tin thức uống";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.Transparent;
            this.btnRefresh.Location = new System.Drawing.Point(458, 150);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(145, 66);
            this.btnRefresh.TabIndex = 13;
            this.btnRefresh.Text = "Làm Mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnEnableRecipes
            // 
            this.btnEnableRecipes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnEnableRecipes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnableRecipes.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnableRecipes.ForeColor = System.Drawing.Color.Transparent;
            this.btnEnableRecipes.Location = new System.Drawing.Point(819, 126);
            this.btnEnableRecipes.Name = "btnEnableRecipes";
            this.btnEnableRecipes.Size = new System.Drawing.Size(187, 79);
            this.btnEnableRecipes.TabIndex = 12;
            this.btnEnableRecipes.Text = "Bật Bảng C.Thức";
            this.btnEnableRecipes.UseVisualStyleBackColor = false;
            this.btnEnableRecipes.Click += new System.EventHandler(this.btnEnableRecipes_Click);
            // 
            // btnFindDrink
            // 
            this.btnFindDrink.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnFindDrink.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindDrink.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFindDrink.ForeColor = System.Drawing.Color.Transparent;
            this.btnFindDrink.Location = new System.Drawing.Point(627, 22);
            this.btnFindDrink.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnFindDrink.Name = "btnFindDrink";
            this.btnFindDrink.Size = new System.Drawing.Size(156, 79);
            this.btnFindDrink.TabIndex = 11;
            this.btnFindDrink.Text = "Tìm Món";
            this.btnFindDrink.UseVisualStyleBackColor = false;
            this.btnFindDrink.Click += new System.EventHandler(this.btnFindDrink_Click);
            // 
            // btnAddDrink
            // 
            this.btnAddDrink.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnAddDrink.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDrink.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddDrink.ForeColor = System.Drawing.Color.Transparent;
            this.btnAddDrink.Location = new System.Drawing.Point(819, 22);
            this.btnAddDrink.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAddDrink.Name = "btnAddDrink";
            this.btnAddDrink.Size = new System.Drawing.Size(187, 79);
            this.btnAddDrink.TabIndex = 10;
            this.btnAddDrink.Text = "Thêm/Sửa Món";
            this.btnAddDrink.UseVisualStyleBackColor = false;
            this.btnAddDrink.Click += new System.EventHandler(this.btnAddDrink_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chứcNăngToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(2083, 40);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem
            // 
            this.chứcNăngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thoátToolStripMenuItem});
            this.chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            this.chứcNăngToolStripMenuItem.Size = new System.Drawing.Size(153, 36);
            this.chứcNăngToolStripMenuItem.Text = "Chức Năng";
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(208, 44);
            this.thoátToolStripMenuItem.Text = "Thoát";
            this.thoátToolStripMenuItem.Click += new System.EventHandler(this.thoátToolStripMenuItem_Click);
            // 
            // frm_DrinkMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(2083, 924);
            this.Controls.Add(this.grbRecipes);
            this.Controls.Add(this.grbDrink);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frm_DrinkMenu";
            this.Text = "Quản Lí Menu";
            this.Load += new System.EventHandler(this.frm_DrinkMenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDrink)).EndInit();
            this.grbRecipes.ResumeLayout(false);
            this.grbRecipes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipes)).EndInit();
            this.grbDrink.ResumeLayout(false);
            this.grbDrink.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDrink;
        private System.Windows.Forms.GroupBox grbRecipes;
        private System.Windows.Forms.ComboBox cmbMaterial;
        private System.Windows.Forms.Button btnUpdateRecipes;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnAddMat;
        private System.Windows.Forms.TextBox txtDrinkName;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnDeleteDrink;
        private System.Windows.Forms.GroupBox grbDrink;
        private System.Windows.Forms.Button btnFindDrink;
        private System.Windows.Forms.Button btnAddDrink;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem chứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblCurrentDrink;
        private System.Windows.Forms.DataGridView dgvRecipes;
        private System.Windows.Forms.Button btnEnableRecipes;
        private System.Windows.Forms.Button btnOff;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtVolume;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnEditRecipes;
        private System.Windows.Forms.Button btnDeleteMat;
        private System.Windows.Forms.Button btnRefresh;
    }
}