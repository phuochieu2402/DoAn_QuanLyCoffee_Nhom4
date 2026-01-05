using DA_Coffee.BUS;
using DA_Coffee.DAL.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mainmenu
{
    public partial class frm_material : Form
    {
        MaterialService materialService = new MaterialService();

        public frm_material()
        {
            InitializeComponent();
        }

        // Sự kiện load form
        private void frm_material_Load(object sender, EventArgs e)
        {
            LoadUnitToComboBox();
            LoadData();
            SetHeader();
            StyleDataGridView(dgvMaterial);
        }

        //Load Đơn vị lên Combobox
        private void LoadUnitToComboBox()
        {
            List<string> units = materialService.GetAllUnits();
            cmbMatUnit.Items.Clear();
            foreach (var unit in units)
            {
                cmbMatUnit.Items.Add(unit);
            }
        }

        // Hàm load dữ liệu lên Grid
        private void LoadData()
        {
            dgvMaterial.DataSource = materialService.GetAllMaterials();
        }

        // Đặt tên cột tiếng Việt cho đẹp
        private void SetHeader()
        {
            if (dgvMaterial.Columns.Count > 0)
            {
                dgvMaterial.Columns["MaNL"].HeaderText = "Mã NL";
                dgvMaterial.Columns["TenNL"].HeaderText = "Tên Nguyên Liệu";
                dgvMaterial.Columns["DonViTinh"].HeaderText = "ĐVT";
                dgvMaterial.Columns["GiaNhap"].HeaderText = "Giá Nhập Chuẩn";
                dgvMaterial.Columns["KhoiLuongTon"].HeaderText = "Tồn Kho";

                // Ẩn các cột quan hệ không cần thiết
                if (dgvMaterial.Columns["CongThucs"] != null) dgvMaterial.Columns["CongThucs"].Visible = false;
                if (dgvMaterial.Columns["ChiTietPhieuNhaps"] != null) dgvMaterial.Columns["ChiTietPhieuNhaps"].Visible = false;
            }
        }

        // Nút thêm nguyên liệu
        private void btn_add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nguyên liệu!");
                return;
            }

            NguyenLieu nl = new NguyenLieu()
            {
                TenNL = txtMatName.Text,
                DonViTinh = cmbMatUnit.Text,
                GiaNhap = numCost.Value,
                KhoiLuongTon = 0 // Mới tạo thì tồn bằng 0
            };

            if (materialService.Add(nl))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
                ResetForm();
            }
            else
            {
                MessageBox.Show("Thêm thất bại (Có thể do trùng tên).");
            }
        }

        // Nút sửa nguyên liệu
        private void btnUpdateMat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMatID.Text))
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần sửa!");
                return;
            }

            NguyenLieu nl = new NguyenLieu()
            {
                MaNL = int.Parse(txtMatID.Text),
                TenNL = txtMatName.Text,
                DonViTinh = cmbMatUnit.Text,
                GiaNhap = numCost.Value
            };

            if (materialService.Update(nl))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
                ResetForm();
            }
            else
            {
                MessageBox.Show("Lỗi cập nhật.");
            }
        }

        // Nút tìm kiếm nguyên liệu
        private void btnFindMat_Click(object sender, EventArgs e)
        {
            dgvMaterial.DataSource = materialService.Search(txtMatName.Text);
        }

        // Nút làm mới
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ResetForm();
            LoadData();
        }

        // Hàm reset form
        private void ResetForm()
        {
            txtMatID.Text = "";
            txtMatName.Text = "";
            numCost.Value = 0;
            txtMatInventory.Text = "";
            cmbMatUnit.SelectedIndex = -1;
        }


        // Click vào 1 dòng trên DataGridView
        private void dgvMaterial_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMaterial.Rows[e.RowIndex];
                txtMatID.Text = row.Cells["MaNL"].Value.ToString();
                txtMatName.Text = row.Cells["TenNL"].Value.ToString();
                cmbMatUnit.Text = row.Cells["DonViTinh"].Value?.ToString(); // Dấu ? để tránh null

                // Xử lý số
                decimal giaNhap = Convert.ToDecimal(row.Cells["GiaNhap"].Value ?? 0);
                numCost.Value = giaNhap;

                txtMatInventory.Text = row.Cells["KhoiLuongTon"].Value?.ToString();
            }
        }

        // Hàm trang trí DataGridView dùng chung
        void StyleDataGridView(DataGridView dgv)
        {
            // 1. Màu nền xen kẽ (Zebra) cho dễ đọc
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.DefaultCellStyle.SelectionBackColor = Color.SeaGreen; // Màu khi chọn dòng
            dgv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgv.BackgroundColor = Color.White; // Màu nền chung của lưới

            // 2. Chỉnh Header (Tiêu đề cột)
            dgv.EnableHeadersVisualStyles = false; // Bắt buộc false mới chỉnh màu được
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(111, 78, 55); // Màu Nâu Cafe
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35; // Cao hơn cho thoáng

            // 3. Chỉnh dòng dữ liệu
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgv.RowTemplate.Height = 30; // Dòng cao thoáng hơn

            // 4. Ẩn cột đầu dòng xấu xí
            dgv.RowHeadersVisible = false;

            // 5. Chế độ chọn full dòng
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
