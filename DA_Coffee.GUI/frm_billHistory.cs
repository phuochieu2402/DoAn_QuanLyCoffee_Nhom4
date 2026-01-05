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

namespace Mainmenu
{
    public partial class frm_billHistory : Form
    {
        private BillService billService = new BillService();
        public frm_billHistory()
        {
            InitializeComponent();
        }

        // Load event của Form
        private void frm_billHistory_Load(object sender, EventArgs e)
        {
            LoadBillList();
            StyleDataGridView(dgvBill);
            StyleDataGridView(dgvDetail);
        }

        // Load danh sách hóa đơn lên dgvBill
        void LoadBillList()
        {
            // BUS đã trả về list 
            dgvBill.DataSource = billService.GetAllBills();

            // 1. Cấu hình các cột CŨ
            if (dgvBill.Columns["MaHD"] != null)
            {
                dgvBill.Columns["MaHD"].HeaderText = "Mã HĐ";
                dgvBill.Columns["MaHD"].Width = 60;
            }
            if (dgvBill.Columns["NgayTao"] != null) dgvBill.Columns["NgayTao"].HeaderText = "Ngày Lập";

            if (dgvBill.Columns["TenKhachHang"] != null)
            {
                dgvBill.Columns["TenKhachHang"].HeaderText = "Khách Hàng";
                dgvBill.Columns["TenKhachHang"].Width = 150;
            }

            // 2. Cấu hình các cột MỚI (Người bán & Ca làm)
            if (dgvBill.Columns["NguoiBan"] != null)
            {
                dgvBill.Columns["NguoiBan"].HeaderText = "Người Bán";
                dgvBill.Columns["NguoiBan"].Width = 120; // Rộng chút để hiện tên dài
            }

            if (dgvBill.Columns["CaLam"] != null)
            {
                dgvBill.Columns["CaLam"].HeaderText = "Ca Trực";
                dgvBill.Columns["CaLam"].Width = 80;
            }

            // 3. Các cột Tiền nong
            if (dgvBill.Columns["GiamGia"] != null)
            {
                dgvBill.Columns["GiamGia"].HeaderText = "Giảm(%)";
                dgvBill.Columns["GiamGia"].Width = 50;
            }
            if (dgvBill.Columns["TongTien"] != null)
            {
                dgvBill.Columns["TongTien"].HeaderText = "Tổng Tiền";
                dgvBill.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                dgvBill.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        // Click vào 1 dòng trong dgvBill
        private void dgvBill_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy MaHD từ dòng được chọn
                DataGridViewRow row = dgvBill.Rows[e.RowIndex];
                if (row.Cells["MaHD"].Value != null)
                {
                    int maHD = (int)row.Cells["MaHD"].Value;
                    LoadBillDetails(maHD);
                }
                if (row.Cells["GiamGia"].Value != null)
                {
                    int giamGia = (int)row.Cells["GiamGia"].Value;

                    if (giamGia > 0)
                    {
                        lblDiscount.Text = $"Đơn hàng này được áp dụng Mã Giảm Giá: {giamGia}%";
                        lblDiscount.ForeColor = System.Drawing.Color.Red; // Màu đỏ cho nổi
                    }
                    else
                    {
                        lblDiscount.Text = "Đơn hàng không áp dụng giảm giá.";
                        lblDiscount.ForeColor = System.Drawing.Color.Black;
                    }
                }
            }
        }

        // Load chi tiết hóa đơn lên dgvDetail
        void LoadBillDetails(int maHD)
        {
            dgvDetail.DataSource = billService.GetBillDetails(maHD);

            // Định dạng cột Grid phải
            if (dgvDetail.Columns["TenMon"] != null) dgvDetail.Columns["TenMon"].HeaderText = "Thức Uống";
            if (dgvDetail.Columns["SoLuong"] != null) dgvDetail.Columns["SoLuong"].HeaderText = "Số Lượng";
            if (dgvDetail.Columns["DonGia"] != null)
            {
                dgvDetail.Columns["DonGia"].HeaderText = "Đơn Giá";
                dgvDetail.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            }
            if (dgvDetail.Columns["ThanhTien"] != null)
            {
                dgvDetail.Columns["ThanhTien"].HeaderText = "Thành Tiền";
                dgvDetail.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
        }

        // Xóa hóa đơn
        private void btnDeleteHistory_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã chọn dòng nào chưa
            if (dgvBill.SelectedRows.Count > 0 || dgvBill.CurrentRow != null)
            {
                int maHD = (int)dgvBill.CurrentRow.Cells["MaHD"].Value;

                // --- BẮT ĐẦU LOGIC XÁC THỰC QUYỀN (MỚI) ---

                // Nếu người đang đăng nhập KHÔNG PHẢI ADMIN
                if (!Session.IsAdmin)
                {
                    // Hiện Form Login Phụ để yêu cầu Quản lý xác nhận
                    frm_loginDrink frmLoginDrink = new frm_loginDrink();

                    // Lệnh ShowDialog() sẽ làm code dừng lại ở đây chờ đến khi Form Login Phụ đóng lại
                    DialogResult result = frmLoginDrink.ShowDialog();

                    if (result != DialogResult.OK)
                    {
                        // Trường hợp: Quản lý bấm Hủy, tắt form, hoặc nhập sai pass
                        return; // Dừng hàm ngay lập tức, KHÔNG XÓA
                    }

                    // Nếu result == OK -> Nghĩa là đã nhập đúng Pass Admin, code chạy tiếp xuống dưới
                }
                // --- KẾT THÚC LOGIC XÁC THỰC ---

                // 2. Hiện thông báo xác nhận xóa (Code cũ của bạn)
                if (MessageBox.Show($"Bạn có chắc muốn xóa hóa đơn số {maHD}?\n(Thao tác này sẽ xóa luôn chi tiết hóa đơn)",
                    "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (billService.DeleteBill(maHD))
                    {
                        MessageBox.Show("Xóa thành công!");
                        LoadBillList();
                        dgvDetail.DataSource = null;
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại!");
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!");
            }
        }


        // Xem chi tiết hóa đơn (Tạm Không dùng)
        private void dgvDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPrintBill_Click(object sender, EventArgs e)
        {
            if (dgvBill.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần in!");
                return;
            }

            int maHD = Convert.ToInt32(dgvBill.CurrentRow.Cells["MaHD"].Value);

            InvoicePrinter printer = new InvoicePrinter();
            printer.Print(maHD);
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
