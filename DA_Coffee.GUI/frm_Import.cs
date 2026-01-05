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
    public partial class frm_Import : Form
    {
        private ImportService import = new ImportService();
        private List<ChiTietPhieuNhap> listChiTietTam = new List<ChiTietPhieuNhap>();

        public frm_Import()
        {
            InitializeComponent();
        }

        // Load From
        private void frm_Import_Load(object sender, EventArgs e)
        {
            LoadNguyenLieu();
            SetupDataGridView();
            cmbMaterialName_SelectedIndexChanged(null, null); // Trigger để lấy giá mặc định
            StyleDataGridView(dgvImport);
        }


        // 1. Load ComboBox
        void LoadNguyenLieu()
        {
            cmbMaterialName.DataSource = import.GetAllNguyenLieu();
            cmbMaterialName.DisplayMember = "TenNL";
            cmbMaterialName.ValueMember = "MaNL";
        }

        // 2. Cấu hình Grid
        void SetupDataGridView()
        {
            // Tắt tự động tạo cột để mình tự định nghĩa hoặc gán datasource thủ công
            dgvImport.AutoGenerateColumns = false;

            // Thêm các cột thủ công nếu chưa thiết kế
            if (dgvImport.Columns.Count == 0)
            {
                dgvImport.Columns.Add("TenNL", "Tên Nguyên Liệu");
                dgvImport.Columns.Add("SoLuong", "Số Lượng");
                dgvImport.Columns.Add("DonGia", "Đơn Giá Nhập");
                dgvImport.Columns.Add("ThanhTien", "Thành Tiền");
            }
        }
        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbMaterialName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMaterialName.SelectedItem != null)
            {
                NguyenLieu nl = (NguyenLieu)cmbMaterialName.SelectedItem;
                // Gợi ý giá nhập gần nhất
                numCost.Value = nl.GiaNhap ?? 0;
                // Reset số lượng về 1
                numCount.Value = 1;
            }
        }

        private void btnAddImport_Click(object sender, EventArgs e)
        {
            if (cmbMaterialName.SelectedItem == null) return;

            NguyenLieu nl = (NguyenLieu)cmbMaterialName.SelectedItem;
            decimal soLuong = numCount.Value;
            decimal donGia = numCost.Value;

            // Kiểm tra xem đã có trong list chưa để cộng dồn
            var existingItem = listChiTietTam.FirstOrDefault(x => x.MaNL == nl.MaNL);
            if (existingItem != null)
            {
                existingItem.SoLuongNhap += soLuong;
                existingItem.DonGiaNhap = donGia; // Cập nhật theo giá mới nhất
            }
            else
            {
                // Tạo object chi tiết mới (chưa có MaPN)
                ChiTietPhieuNhap item = new ChiTietPhieuNhap()
                {
                    MaNL = nl.MaNL,
                    SoLuongNhap = soLuong,
                    DonGiaNhap = donGia,
                    // Lưu tạm tên để hiển thị lên Grid (vì class CTPN không có property TenNL)
                    // Mẹo: Bạn có thể dùng thuộc tính Navigation Property hoặc tạo class DTO. 
                    // Ở đây tôi gán tạm vào Tag hoặc hiển thị thủ công.
                };
                listChiTietTam.Add(item);
            }
            RenderGrid();
        }

        // 5. Hiển thị lại Grid từ List tạm
        void RenderGrid()
        {
            dgvImport.Rows.Clear();
            decimal tongTienPhieu = 0;

            foreach (var item in listChiTietTam)
            {
                // Lấy tên NL để hiển thị (do trong item chỉ có MaNL)
                string tenNL = cmbMaterialName.Items.Cast<NguyenLieu>()
                                .FirstOrDefault(x => x.MaNL == item.MaNL)?.TenNL;

                decimal thanhTien = item.SoLuongNhap * item.DonGiaNhap;
                tongTienPhieu += thanhTien;

                dgvImport.Rows.Add(tenNL, item.SoLuongNhap, item.DonGiaNhap, thanhTien);
            }

            lblTotal.Text = $"{tongTienPhieu:N0} VNĐ";
        }

        private void btnDeleteImport_Click(object sender, EventArgs e)
        {
            if (dgvImport.CurrentRow != null && dgvImport.CurrentRow.Index >= 0)
            {
                // Xóa theo index
                int index = dgvImport.CurrentRow.Index;
                if (index < listChiTietTam.Count)
                {
                    listChiTietTam.RemoveAt(index);
                    RenderGrid();
                }
            }
        }

        // 7. NÚT LƯU PHIẾU NHẬP (QUAN TRỌNG NHẤT)
        private void btnSaveImport_Click(object sender, EventArgs e)
        {
            if (listChiTietTam.Count == 0)
            {
                MessageBox.Show("Chưa có nguyên liệu nào trong phiếu nhập!");
                return;
            }

            if (MessageBox.Show("Xác nhận nhập kho? Kho sẽ được cộng thêm số lượng ngay lập tức.",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (import.CreatePhieuNhap(listChiTietTam))
                {
                    MessageBox.Show("Nhập hàng thành công! Kho đã được cập nhật.");

                    // Reset form
                    listChiTietTam.Clear();
                    RenderGrid();
                    numCount.Value = 1;
                }
                else
                {
                    MessageBox.Show("Có lỗi xảy ra khi lưu phiếu nhập.", "Lỗi");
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
    }
}
