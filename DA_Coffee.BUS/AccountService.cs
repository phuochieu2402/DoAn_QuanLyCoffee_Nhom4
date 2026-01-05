using DA_Coffee.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA_Coffee.BUS
{
    // Nơi này chứa mọi dịch vụ liên quan đến tài khoản (quản trị viên)
    public class AccountService
    {
        private Model1 db = new Model1();

        // 1. Hàm kiểm tra đăng nhập (Đã sửa logic theo LoaiTK)
        public int CheckLogin(string user, string pass)
        {
            // Tìm tài khoản khớp User và Pass
            var acc = db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == user && x.MatKhau == pass);

            if (acc == null)
            {
                return -1; // Sai tài khoản hoặc mật khẩu
            }

            // SỬA: Thay vì check tên "admin", ta check cột LoaiTK từ Database
            // Quy ước trong SQL của bạn: 1 = Admin, 0 = Staff
            if (acc.LoaiTK == 1)
            {
                return 1; // Là Admin
            }
            else
            {
                return 0; // Là Staff
            }
        }

        // 2. Hàm lấy thông tin tài khoản (Để dùng cho các Form khác)
        public TaiKhoan GetAccountByUsername(string user)
        {
            return db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == user);
        }

        // 3. Hàm Thêm Tài Khoản Mới (Cần thiết vì MaTK giờ là tự tăng)
        public bool AddAccount(TaiKhoan newAcc)
        {
            try
            {
                // Kiểm tra trùng tên đăng nhập trước
                var existing = db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == newAcc.TenDangNhap);
                if (existing != null) return false; // Đã tồn tại

                // Không cần gán MaTK vì Database tự sinh (Identity)
                db.TaiKhoans.Add(newAcc);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // 4. Hàm Đổi Mật Khẩu (Ví dụ thêm)
        public bool ChangePassword(string username, string newPass)
        {
            var acc = db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == username);
            if (acc != null)
            {
                acc.MatKhau = newPass;
                db.SaveChanges(); // Entity Framework tự detect thay đổi và update
                return true;
            }
            return false;
        }
        // 5. Hàm Lấy tất cả tên đăng nhập
        public List<string> GetAllUsernames()
        {
            // Chỉ lấy list string tên đăng nhập
            return db.TaiKhoans.Select(x => x.TenDangNhap).ToList();
        }
    }
}
