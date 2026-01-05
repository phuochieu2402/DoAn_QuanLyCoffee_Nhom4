using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DA_Coffee.DAL.Models; 

namespace DA_Coffee.BUS
{
    public class BillService
    {
        private Model1 db = new Model1();

        // 1. THANH TOÁN (Đã sửa: Thêm MaNV và CaLam)
        // Lưu ý: GUI gọi hàm này sẽ bị báo đỏ, bạn cần vào Form truyền thêm 2 biến này vào.
        public bool Checkout(List<CartItem> cart, int? maKH, int maNV, string caLam, int discount, decimal tongTien)
        {
            
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // A. Tạo Hóa Đơn (Header)
                    HoaDon bill = new HoaDon()
                    {
                        NgayTao = DateTime.Now,
                        // Nếu có MaKH thì lấy tên khách, không thì để "Khách vãng lai"
                        TenKhachHang = maKH == null ? "Khách vãng lai" : db.KhachHangs.Find(maKH)?.TenKhach ?? "Khách vãng lai",
                        MaKH = maKH,

                        // --- CẬP NHẬT TRƯỜNG MỚI ---
                        MaNV = maNV,    // Bắt buộc (INT NOT NULL)
                        CaLam = caLam,  // Lưu ca làm việc
                        // ----------------------------

                        GiamGia = discount,
                        TongTien = tongTien
                    };

                    db.HoaDons.Add(bill);
                    db.SaveChanges(); // Lưu ngay để sinh MaHD (Identity)


                    // B. Tạo Chi Tiết Hóa Đơn (Details)
                    ProductService prodService = new ProductService();
                    foreach (var item in cart)
                    {
                        ChiTietHoaDon detail = new ChiTietHoaDon()
                        {
                            MaHD = bill.MaHD, // Lấy ID vừa sinh ra
                            MaMon = item.MaMon,
                            SoLuong = item.SoLuong,
                            DonGia = item.DonGia
                        };
                        db.ChiTietHoaDons.Add(detail);

                        // (Gợi ý: Nếu sau này làm trừ kho, hãy gọi hàm trừ kho của NguyenLieuService tại đây)
                        prodService.DeductInventory(item.MaMon, item.SoLuong);
                    }

                    db.SaveChanges();
                    transaction.Commit(); // Xác nhận giao dịch thành công
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    transaction.Rollback(); // Có lỗi thì hoàn tác tất cả
                    return false;
                }
            }
        }

        // 2. LẤY DANH SÁCH HÓA ĐƠN (Cho Grid bên Trái)
        public dynamic GetAllBills()
        {
            // Chọn các trường cần thiết để hiển thị
            // Tận dụng Navigation Property "NhanVien" để lấy tên nhân viên thay vì chỉ hiện MaNV
            return db.HoaDons.Select(x => new
            {
                x.MaHD,
                x.NgayTao,
                x.TenKhachHang,
                // Lấy tên nhân viên bán hàng (xử lý null an toàn)
                NguoiBan = x.NhanVien != null ? x.NhanVien.TenNV : "Không rõ",
                x.CaLam,
                x.GiamGia,
                x.TongTien
            }).OrderByDescending(x => x.NgayTao).ToList();
        }

        // 3. LẤY CHI TIẾT HÓA ĐƠN (Cho Grid bên Phải)
        // Hàm này giữ nguyên logic vì cấu trúc ChiTietHoaDon không đổi nhiều về mặt hiển thị
        public dynamic GetBillDetails(int maHD)
        {
            return db.ChiTietHoaDons
                     .Where(x => x.MaHD == maHD)
                     .Select(x => new
                     {
                         // Giả định bảng ThucUong vẫn có cột TenMon
                         TenMon = x.ThucUong.TenMon,
                         x.SoLuong,
                         x.DonGia,
                         ThanhTien = x.SoLuong * x.DonGia
                     }).ToList();
        }

        // 4. XÓA HÓA ĐƠN
        public bool DeleteBill(int maHD)
        {
            try
            {
                var bill = db.HoaDons.Find(maHD);
                if (bill != null)
                {
                    db.HoaDons.Remove(bill);
                    // Lưu ý: Nếu Database SQL không set "ON DELETE CASCADE", 
                    // dòng này sẽ lỗi. Nếu lỗi, báo tôi để tôi viết code xóa thủ công ChiTietHoaDon trước.
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // 5. LẤY HÓA ĐƠN THEO MÃ (Dùng cho In Ấn hoặc Xem Chi Tiết)
        public HoaDon GetBillById(int maHD)
        {
            // Lấy hóa đơn và nạp sẵn các dữ liệu liên quan (Eager Loading)
            // Lưu ý: Nếu EF của bạn không tự nạp NhanVien/KhachHang, ta phải query kỹ
            var bill = db.HoaDons.Find(maHD);

            // Đảm bảo load danh sách chi tiết
            if (bill != null)
            {
                // Gọi dòng này để EF tải dữ liệu chi tiết vào bộ nhớ
                var details = db.ChiTietHoaDons.Where(x => x.MaHD == maHD).ToList();

                // Map tên món ăn vào chi tiết (vì trong ChiTietHoaDon chỉ có MaMon)
                foreach (var d in details)
                {
                    d.ThucUong = db.ThucUongs.Find(d.MaMon);
                }

                // Map nhân viên và khách hàng nếu chưa có
                if (bill.NhanVien == null && bill.MaNV > 0)
                    bill.NhanVien = db.NhanViens.Find(bill.MaNV);

                if (bill.KhachHang == null && bill.MaKH != null)
                    bill.KhachHang = db.KhachHangs.Find(bill.MaKH);
            }
            return bill;
        }
    }
}
