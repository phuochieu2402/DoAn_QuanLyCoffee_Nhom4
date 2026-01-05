using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DA_Coffee.BUS;       // Gọi BUS
using DA_Coffee.DAL.Models; // Gọi DAL (Relaxed Layer)

namespace Mainmenu
{
    public partial class frm_Customer : Form
    {
        //Khởi tạo BUS
        private readonly CustomerService customerService = new CustomerService();

        // Biến lưu ID khách hàng đang chọn (để xóa)
        private int selectedCustomerID = -1;

        public frm_Customer()
        {
            InitializeComponent();
        }

        private void frm_Customer_Load(object sender, EventArgs e)
        {
            // 
            btnDelete.Enabled = false;
            LoadData();
            StyleDataGridView(dgvCustomer);
        }

        // Hàm dùng chung để load dữ liệu lên Grid
        private void LoadData(List<KhachHang> list = null)
        {
            // Nếu không truyền list vào thì lấy tất cả
            if (list == null)
            {
                list = customerService.GetAllCustomers();
            }

            // Đổ vào GridView
            dgvCustomer.DataSource = null; // Reset để tránh lỗi
            dgvCustomer.DataSource = list;

            // Cấu hình hiển thị cột 
            SetupGridView();

            // Cập nhật tổng số khách hàng
            txtCount.Text = list.Count.ToString();
        }

        // Cấu hình hiển thị cột cho DataGridView
        private void SetupGridView()
        {
            // Ẩn cột không cần thiết (Ví dụ danh sách Hóa đơn quan hệ)
            if (dgvCustomer.Columns["HoaDons"] != null)
                dgvCustomer.Columns["HoaDons"].Visible = false;

            // Đặt tên tiếng Việt cho tiêu đề
            if (dgvCustomer.Columns["TenKhach"] != null)
                dgvCustomer.Columns["TenKhach"].HeaderText = "Tên Khách Hàng";

            if (dgvCustomer.Columns["SoDienThoai"] != null)
                dgvCustomer.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";

            if (dgvCustomer.Columns["NgayDangKy"] != null)
                dgvCustomer.Columns["NgayDangKy"].HeaderText = "Ngày Đăng Ký";

            // Chỉnh độ rộng
            dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        //Nút thêm Khách Hàng
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string ten = txtName.Text.Trim();
            string sdt = txtPhone.Text.Trim();

            // Validation tại GUI
            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(sdt))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên và Số điện thoại!", "Cảnh báo");
                return;
            }

            // Gọi BUS thêm
            string result = customerService.AddCustomer(ten, sdt);

            if (result == "")
            {
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo");
                LoadData(); // Refresh lại danh sách
                txtName.Text = "";
                txtPhone.Text = "";
            }
            else
            {
                MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Nút Tìm Kiếm
        private void txtFind_Click(object sender, EventArgs e)
        {
            string keyword = "";

            // Ưu tiên tìm theo cái nào người dùng đang nhập
            if (!string.IsNullOrEmpty(txtName.Text))
                keyword = txtName.Text.Trim();
            else if (!string.IsNullOrEmpty(txtPhone.Text))
                keyword = txtPhone.Text.Trim();

            // Nếu cả 2 ô đều trống thì load lại tất cả
            if (string.IsNullOrEmpty(keyword))
            {
                LoadData();
                return;
            }

            // Gọi BUS tìm kiếm
            var resultList = customerService.SearchCustomers(keyword);
            LoadData(resultList); // Load list kết quả tìm được
        }

        // Bắt sự kiện khi click vào một ô trong DataGridView
        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnDelete.Enabled = true;
            // Kiểm tra xem có click vào dòng hợp lệ không
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomer.Rows[e.RowIndex];

                // Lấy ID khách hàng (Giả sử cột MaKH là cột đầu tiên hoặc có tên MaKH)
                // Lưu ý: Cần chắc chắn tên cột "MaKH" đúng với DataPropertyName
                if (row.Cells["MaKH"].Value != null)
                {
                    selectedCustomerID = (int)row.Cells["MaKH"].Value;

                    // (Tùy chọn) Đổ ngược dữ liệu lên TextBox để người dùng thấy
                    txtName.Text = row.Cells["TenKhach"].Value.ToString();
                    txtPhone.Text = row.Cells["SoDienThoai"].Value.ToString();
                }
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomerID == -1)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng trong danh sách để xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Gọi BUS xóa
                string result = customerService.DeleteCustomer(selectedCustomerID);

                if (result == "")
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    selectedCustomerID = -1; // Reset selection
                    txtName.Text = "";
                    txtPhone.Text = "";
                }
                else
                {
                    MessageBox.Show(result, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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
