using DA_Coffee.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA_Coffee.BUS
{
    // Nơi này chứa mọi dịch vụ liên quan đến khách hàng (thông tin khách hàng, lịch sử mua hàng, v.v.)
    public class CustomerService
    {
        private readonly Model1 db = new Model1();

        //Lấy tất cả khách hàng
        public List<KhachHang> GetAllCustomers()
        {
            return db.KhachHangs.ToList();
        }

        //Tìm kiếm khách hàng theo tên hoặc số điện thoại
        public List<KhachHang> SearchCustomers(string keyword)
        {
            return db.KhachHangs
                     .Where(kh => kh.TenKhach.Contains(keyword) || kh.SoDienThoai.Contains(keyword))
                     .ToList();
        }

        //Thêm khách hàng mới
        public string AddCustomer(string ten, string sdt)
        {
            // Kiểm tra trùng số điện thoại
            bool isExist = db.KhachHangs.Any(x => x.SoDienThoai == sdt);
            if (isExist) return "Số điện thoại này đã được đăng ký!";

            try
            {
                KhachHang kh = new KhachHang()
                {
                    TenKhach = ten,
                    SoDienThoai = sdt,
                    NgayDangKy = DateTime.Now // Tự động lấy ngày hiện tại
                };

                db.KhachHangs.Add(kh);
                db.SaveChanges();
                return ""; // Thành công
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }

        // 4. Xóa khách hàng
        public string DeleteCustomer(int maKH)
        {
            var kh = db.KhachHangs.Find(maKH);
            if (kh == null) return "Khách hàng không tồn tại!";

            // QUAN TRỌNG: Kiểm tra xem khách đã mua hàng chưa?
            // Nếu khách đã có Hóa đơn, KHÔNG ĐƯỢC XÓA để bảo toàn lịch sử doanh thu
            if (kh.HoaDons.Count > 0)
            {
                return "Không thể xóa khách hàng này vì họ đã có lịch sử mua hàng!";
            }

            try
            {
                db.KhachHangs.Remove(kh);
                db.SaveChanges();
                return ""; // Thành công
            }
            catch (Exception ex)
            {
                return "Lỗi khi xóa: " + ex.Message;
            }
        }

        // Tìm khách hàng theo số điện thoại chính xác
        public KhachHang GetCustomerByPhoneExact(string phone)
        {
            return db.KhachHangs.FirstOrDefault(x => x.SoDienThoai == phone.Trim());
        }
    }
}
