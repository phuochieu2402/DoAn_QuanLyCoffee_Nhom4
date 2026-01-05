using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DA_Coffee.BUS;
using DA_Coffee.DAL.Models;

namespace Mainmenu
{
    public partial class frm_StaffManager : Form
    {
        private StaffService staff = new StaffService();
        private int currentMaNV = -1;

        public frm_StaffManager()
        {
            InitializeComponent();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_StaffManager_Load(object sender, EventArgs e)
        {
            LoadData();
            BindGrid();

            // Cài đặt mặc định cho ComboBox Chức vụ
            cmbPosition.Items.Clear();
            cmbPosition.Items.Add("Quản lý");    // Tương ứng LoaiTK = 1
            cmbPosition.Items.Add("Nhân viên");  // Tương ứng LoaiTK = 0
            cmbPosition.SelectedIndex = 1;       // Mặc định chọn Nhân viên
            StyleDataGridView(dgvStaff);
        }

        private void LoadData()
        {
            // Hàm này trong BUS đã Join bảng để lấy cả Tên đăng nhập
            dgvStaff.DataSource = staff.GetAllNhanVien();
        }

        // Hàm này để đổi tên cột hiển thị trong DataGridView
        private void BindGrid()
        {
            if (dgvStaff.Columns.Count > 0)
            {
                dgvStaff.Columns["MaNV"].HeaderText = "Mã NV";
                dgvStaff.Columns["TenNV"].HeaderText = "Họ Tên";
                dgvStaff.Columns["SoDienThoai"].HeaderText = "SĐT";
                dgvStaff.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                dgvStaff.Columns["ChucVu"].HeaderText = "Chức Vụ (NV)";

                // Các cột lấy từ bảng TaiKhoan (do BUS trả về dynamic object)
                dgvStaff.Columns["TenDangNhap"].HeaderText = "Tài Khoản";
                dgvStaff.Columns["QuyenHan"].HeaderText = "Quyền Hệ Thống";
            }
        }

        // Sự kiện khi click vào 1 dòng trong DataGridView
        private void dgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStaff.Rows[e.RowIndex];

                // Lưu lại ID để dùng cho nút Sửa
                currentMaNV = Convert.ToInt32(row.Cells["MaNV"].Value);

                // Đổ thông tin nhân viên
                txtStaffName.Text = row.Cells["TenNV"].Value.ToString();
                txtStaffPhone.Text = row.Cells["SoDienThoai"].Value?.ToString();
                txtStaffAddress.Text = row.Cells["DiaChi"].Value?.ToString();

                // Xử lý chức vụ (string) để chọn đúng combobox
                string chucVu = row.Cells["ChucVu"].Value?.ToString();
                cmbPosition.SelectedItem = chucVu; // Chọn item trùng tên

               
                // Lưu ý: Mật khẩu thường không hiển thị lại vì lý do bảo mật, 
                txtUsername.Text = row.Cells["TenDangNhap"].Value?.ToString();
                txtPassword.Text = ""; // Reset ô mật khẩu để tránh người khác nhìn thấy

                // Khóa ô Tên đăng nhập khi đang xem/sửa (vì User thường cố định)
                txtUsername.ReadOnly = true;
            }
        }

        // Sự kiện nút Thêm nhân viên
        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập liệu
            if (string.IsNullOrWhiteSpace(txtStaffName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ: Họ tên, Tên đăng nhập và Mật khẩu!");
                return;
            }

            // Tạo object Nhân viên
            NhanVien nv = new NhanVien()
            {
                TenNV = txtStaffName.Text,
                SoDienThoai = txtStaffPhone.Text,
                DiaChi = txtStaffAddress.Text,
                ChucVu = cmbPosition.Text 
            };

            // Xác định quyền hạn (LoaiTK) dựa trên ComboBox
            int loaiTK = cmbPosition.Text == "Quản lý" ? 1 : 0;

            // Gọi BUS: Hàm này sẽ tạo Tài khoản trước -> Lấy ID -> Tạo Nhân viên
            if (staff.AddNhanVien(nv, txtUsername.Text, txtPassword.Text, loaiTK))
            {
                MessageBox.Show("Thêm nhân viên và tài khoản thành công!");
                LoadData();
                ResetForm();
            }
            else
            {
                MessageBox.Show("Thêm thất bại! Có thể Tên đăng nhập đã tồn tại.");
            }
        }

        // Sự kiện nút Cập nhật nhân viên
        private void btnUpdateStaff_Click(object sender, EventArgs e)
        {
            if (currentMaNV == -1)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            NhanVien nvMoi = new NhanVien()
            {
                MaNV = currentMaNV,
                TenNV = txtStaffName.Text,
                SoDienThoai = txtStaffPhone.Text,
                DiaChi = txtStaffAddress.Text,
                ChucVu = cmbPosition.Text
            };

            if (staff.UpdateNhanVien(nvMoi))
            {
                MessageBox.Show("Cập nhật hồ sơ nhân viên thành công!");
                LoadData();
                ResetForm();
            }
            else
            {
                MessageBox.Show("Lỗi khi cập nhật.");
            }

        }

        // Hàm làm mới form
        private void ResetForm()
        {
            txtStaffName.Text = "";
            txtStaffPhone.Text = "";
            txtStaffAddress.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtUsername.ReadOnly = false; // Mở lại cho nhập nếu muốn thêm mới
            currentMaNV = -1;
            cmbPosition.SelectedIndex = 1;
        }

        // Sự kiện nút Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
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
    }
}
