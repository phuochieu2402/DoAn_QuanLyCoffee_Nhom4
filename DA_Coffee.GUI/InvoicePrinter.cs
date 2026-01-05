using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DA_Coffee.BUS;
using DA_Coffee.DAL.Models;
using System.Drawing; // Dùng để vẽ
using System.Drawing.Printing; // Dùng để in
using System.Windows.Forms;

namespace Mainmenu
{
    public class InvoicePrinter
    {
        private BillService billService = new BillService();
        private int _maHD;
        private HoaDon _billToPrint;

        // Hàm chính để gọi in
        public void Print(int maHD)
        {
            _maHD = maHD;
            _billToPrint = billService.GetBillById(maHD);

            if (_billToPrint == null)
            {
                MessageBox.Show("Không tìm thấy hóa đơn!");
                return;
            }

            // 1. Cấu hình máy in
            PrintDocument pDoc = new PrintDocument();
            pDoc.PrintPage += new PrintPageEventHandler(pDoc_PrintPage);

            // 2. Hiện khung xem trước (Print Preview)
            PrintPreviewDialog pDlg = new PrintPreviewDialog();
            pDlg.Document = pDoc;

            // Phóng to khung review cho dễ nhìn
            pDlg.Width = 800;
            pDlg.Height = 600;

            // Hiển thị dialog
            pDlg.ShowDialog();

            // Nếu muốn in thẳng luôn không cần xem trước thì dùng: pDoc.Print();
        }

        // SỰ KIỆN VẼ HÓA ĐƠN
        private void pDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            // A. Cài đặt Font chữ và kích thước
            Graphics g = e.Graphics;
            Font fontHeader = new Font("Arial", 16, FontStyle.Bold);
            Font fontRegular = new Font("Arial", 10, FontStyle.Regular);
            Font fontBold = new Font("Arial", 10, FontStyle.Bold);
            Font fontSmall = new Font("Arial", 8, FontStyle.Italic);

            Brush brush = Brushes.Black;

            // Tọa độ bắt đầu vẽ (x, y)
            float x = 10;
            float y = 10;
            float width = e.PageBounds.Width - 20; // Trừ lề
            float height = 0; // Dùng để xuống dòng

            StringFormat centerAlign = new StringFormat() { Alignment = StringAlignment.Center };
            StringFormat rightAlign = new StringFormat() { Alignment = StringAlignment.Far };
            StringFormat leftAlign = new StringFormat() { Alignment = StringAlignment.Near };

            // --- BẮT ĐẦU VẼ ---

            // 1. Tên Quán
            g.DrawString("DA COFFEE SHOP", fontHeader, brush, new RectangleF(x, y, width, 30), centerAlign);
            y += 30;
            g.DrawString("Dĩ An, Bình Dương", fontRegular, brush, new RectangleF(x, y, width, 20), centerAlign);
            y += 20;
            g.DrawString("Hotline: 0909.123.456", fontRegular, brush, new RectangleF(x, y, width, 20), centerAlign);
            y += 30;

            // Kẻ đường gạch ngang
            g.DrawLine(Pens.Black, x, y, x + width, y);
            y += 10;

            // 2. Thông tin Hóa đơn
            g.DrawString($"Mã HĐ: {_billToPrint.MaHD}", fontBold, brush, x, y);
            y += 20;
            g.DrawString($"Ngày: {_billToPrint.NgayTao:dd/MM/yyyy HH:mm}", fontRegular, brush, x, y);
            y += 20;

            string tenNV = _billToPrint.NhanVien != null ? _billToPrint.NhanVien.TenNV : "Admin";
            g.DrawString($"Thu ngân: {tenNV}", fontRegular, brush, x, y);
            y += 20;

            string tenKhach = _billToPrint.TenKhachHang ?? "Khách vãng lai";
            g.DrawString($"Khách hàng: {tenKhach}", fontRegular, brush, x, y);
            y += 30;

            // 3. Tiêu đề bảng
            // Chia cột: Tên món (50%), SL (15%), ĐG (15%), TT (20%)
            float col1 = x;
            float col2 = x + width * 0.5f;
            float col3 = x + width * 0.65f;
            float col4 = x + width * 0.8f;

            g.DrawString("Tên món", fontBold, brush, col1, y);
            g.DrawString("SL", fontBold, brush, col2, y);
            g.DrawString("Đơn giá", fontBold, brush, col3, y);
            g.DrawString("T.Tiền", fontBold, brush, width + 10, y, rightAlign); // Căn phải cột tiền
            y += 20;
            g.DrawLine(Pens.Black, x, y, x + width, y); // Gạch chân tiêu đề
            y += 10;

            // 4. Danh sách món ăn
            foreach (var item in _billToPrint.ChiTietHoaDons)
            {
                string tenMon = item.ThucUong != null ? item.ThucUong.TenMon : "Món đã xóa";

                // Vẽ tên món (có thể dài nên vẽ trong khung)
                g.DrawString(tenMon, fontRegular, brush, new RectangleF(col1, y, width * 0.5f, 40));

                g.DrawString(item.SoLuong.ToString(), fontRegular, brush, col2, y);
                g.DrawString(string.Format("{0:N0}", item.DonGia), fontRegular, brush, col3, y);

                decimal thanhTien = (item.SoLuong * item.DonGia) ?? 0;
                g.DrawString(string.Format("{0:N0}", thanhTien), fontRegular, brush, width + 10, y, rightAlign);

                y += 25; // Xuống dòng
            }

            y += 10;
            g.DrawLine(Pens.Black, x, y, x + width, y);
            y += 10;

            // 5. Tổng cộng
            decimal tongTien = _billToPrint.TongTien ?? 0;
            int giamGia = _billToPrint.GiamGia ?? 0;

            // Tính ngược lại tổng gốc để hiển thị (vì trong DB lưu tổng đã giảm)
            // Hoặc hiển thị trực tiếp nếu bạn muốn

            g.DrawString("Giảm giá (%):", fontRegular, brush, col3, y, rightAlign); // Căn sát cột tiền
            g.DrawString($"-{giamGia}%", fontRegular, brush, width + 10, y, rightAlign);
            y += 20;

            g.DrawString("TỔNG TIỀN:", fontBold, brush, col3, y, rightAlign);
            g.DrawString(string.Format("{0:N0} VNĐ", tongTien), fontHeader, brush, width + 10, y, rightAlign);
            y += 40;

            // 6. Lời cảm ơn
            g.DrawString("Cảm ơn quý khách & Hẹn gặp lại!", fontSmall, brush, new RectangleF(x, y, width, 20), centerAlign);
            y += 20;
            g.DrawString("Wifi: DaCoffee / Pass: 12345678", fontSmall, brush, new RectangleF(x, y, width, 20), centerAlign);
        }
    }
}
