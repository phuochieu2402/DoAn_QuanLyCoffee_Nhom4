namespace Mainmenu
{
    partial class frm_material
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
            this.dgvMaterial = new System.Windows.Forms.DataGridView();
            this.btnAddMat = new System.Windows.Forms.Button();
            this.btnUpdateMat = new System.Windows.Forms.Button();
            this.txtMatName = new System.Windows.Forms.TextBox();
            this.txtMatInventory = new System.Windows.Forms.TextBox();
            this.gb_material_info = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numCost = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbMatUnit = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMatID = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnFindMat = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.chứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterial)).BeginInit();
            this.gb_material_info.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvMaterial
            // 
            this.dgvMaterial.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMaterial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaterial.Location = new System.Drawing.Point(20, 399);
            this.dgvMaterial.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvMaterial.Name = "dgvMaterial";
            this.dgvMaterial.RowHeadersWidth = 51;
            this.dgvMaterial.RowTemplate.Height = 24;
            this.dgvMaterial.Size = new System.Drawing.Size(1312, 424);
            this.dgvMaterial.TabIndex = 0;
            this.dgvMaterial.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMaterial_CellClick);
            // 
            // btnAddMat
            // 
            this.btnAddMat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnAddMat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddMat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddMat.ForeColor = System.Drawing.Color.White;
            this.btnAddMat.Location = new System.Drawing.Point(811, 128);
            this.btnAddMat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAddMat.Name = "btnAddMat";
            this.btnAddMat.Size = new System.Drawing.Size(246, 100);
            this.btnAddMat.TabIndex = 2;
            this.btnAddMat.Text = "Thêm Nguyên Liệu";
            this.btnAddMat.UseVisualStyleBackColor = false;
            this.btnAddMat.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btnUpdateMat
            // 
            this.btnUpdateMat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnUpdateMat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateMat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateMat.ForeColor = System.Drawing.Color.White;
            this.btnUpdateMat.Location = new System.Drawing.Point(811, 251);
            this.btnUpdateMat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnUpdateMat.Name = "btnUpdateMat";
            this.btnUpdateMat.Size = new System.Drawing.Size(246, 100);
            this.btnUpdateMat.TabIndex = 3;
            this.btnUpdateMat.Text = "Cập Nhật Nguyên Liệu";
            this.btnUpdateMat.UseVisualStyleBackColor = false;
            this.btnUpdateMat.Click += new System.EventHandler(this.btnUpdateMat_Click);
            // 
            // txtMatName
            // 
            this.txtMatName.Location = new System.Drawing.Point(214, 105);
            this.txtMatName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMatName.Name = "txtMatName";
            this.txtMatName.Size = new System.Drawing.Size(291, 31);
            this.txtMatName.TabIndex = 4;
            // 
            // txtMatInventory
            // 
            this.txtMatInventory.Location = new System.Drawing.Point(214, 266);
            this.txtMatInventory.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMatInventory.Name = "txtMatInventory";
            this.txtMatInventory.ReadOnly = true;
            this.txtMatInventory.Size = new System.Drawing.Size(261, 31);
            this.txtMatInventory.TabIndex = 6;
            // 
            // gb_material_info
            // 
            this.gb_material_info.Controls.Add(this.label5);
            this.gb_material_info.Controls.Add(this.numCost);
            this.gb_material_info.Controls.Add(this.label4);
            this.gb_material_info.Controls.Add(this.label3);
            this.gb_material_info.Controls.Add(this.label2);
            this.gb_material_info.Controls.Add(this.cmbMatUnit);
            this.gb_material_info.Controls.Add(this.label1);
            this.gb_material_info.Controls.Add(this.txtMatName);
            this.gb_material_info.Controls.Add(this.txtMatInventory);
            this.gb_material_info.Controls.Add(this.txtMatID);
            this.gb_material_info.Location = new System.Drawing.Point(13, 75);
            this.gb_material_info.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gb_material_info.Name = "gb_material_info";
            this.gb_material_info.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gb_material_info.Size = new System.Drawing.Size(783, 314);
            this.gb_material_info.TabIndex = 7;
            this.gb_material_info.TabStop = false;
            this.gb_material_info.Text = "Thông Tin Nguyên Liệu";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 214);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 25);
            this.label5.TabIndex = 14;
            this.label5.Text = "GIá Nhập:";
            // 
            // numCost
            // 
            this.numCost.Location = new System.Drawing.Point(214, 214);
            this.numCost.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numCost.Name = "numCost";
            this.numCost.Size = new System.Drawing.Size(120, 31);
            this.numCost.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 156);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 25);
            this.label4.TabIndex = 12;
            this.label4.Text = "Đơn Vị Tính:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 266);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(165, 25);
            this.label3.TabIndex = 11;
            this.label3.Text = "Lượng Tồn Kho:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 53);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(175, 25);
            this.label2.TabIndex = 10;
            this.label2.Text = "Mã Nguyên Liệu:";
            // 
            // cmbMatUnit
            // 
            this.cmbMatUnit.FormattingEnabled = true;
            this.cmbMatUnit.Location = new System.Drawing.Point(214, 156);
            this.cmbMatUnit.Name = "cmbMatUnit";
            this.cmbMatUnit.Size = new System.Drawing.Size(121, 33);
            this.cmbMatUnit.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 105);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(182, 25);
            this.label1.TabIndex = 9;
            this.label1.Text = "Tên Nguyên Liệu:";
            // 
            // txtMatID
            // 
            this.txtMatID.Location = new System.Drawing.Point(214, 53);
            this.txtMatID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMatID.Name = "txtMatID";
            this.txtMatID.Size = new System.Drawing.Size(121, 31);
            this.txtMatID.TabIndex = 5;
            this.txtMatID.Visible = false;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1081, 251);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(246, 100);
            this.btnRefresh.TabIndex = 12;
            this.btnRefresh.Text = "Làm Mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnFindMat
            // 
            this.btnFindMat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.btnFindMat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFindMat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFindMat.ForeColor = System.Drawing.Color.White;
            this.btnFindMat.Location = new System.Drawing.Point(1081, 128);
            this.btnFindMat.Name = "btnFindMat";
            this.btnFindMat.Size = new System.Drawing.Size(246, 100);
            this.btnFindMat.TabIndex = 8;
            this.btnFindMat.Text = "Tìm Nguyên Liệu";
            this.btnFindMat.UseVisualStyleBackColor = false;
            this.btnFindMat.Click += new System.EventHandler(this.btnFindMat_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chứcNăngToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1345, 40);
            this.menuStrip1.TabIndex = 13;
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
            // frm_material
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1345, 837);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnFindMat);
            this.Controls.Add(this.gb_material_info);
            this.Controls.Add(this.btnUpdateMat);
            this.Controls.Add(this.btnAddMat);
            this.Controls.Add(this.dgvMaterial);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frm_material";
            this.Text = "Kho Nguyên Liệu";
            this.Load += new System.EventHandler(this.frm_material_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterial)).EndInit();
            this.gb_material_info.ResumeLayout(false);
            this.gb_material_info.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMaterial;
        private System.Windows.Forms.Button btnAddMat;
        private System.Windows.Forms.Button btnUpdateMat;
        private System.Windows.Forms.TextBox txtMatName;
        private System.Windows.Forms.TextBox txtMatInventory;
        private System.Windows.Forms.GroupBox gb_material_info;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFindMat;
        private System.Windows.Forms.ComboBox cmbMatUnit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numCost;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMatID;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem chứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
    }
}