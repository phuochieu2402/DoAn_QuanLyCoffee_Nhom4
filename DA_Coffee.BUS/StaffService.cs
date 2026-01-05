using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DA_Coffee.DAL.Models;

namespace DA_Coffee.BUS
{
    public class StaffService
    {
        private Model1 db = new Model1();

        // 1. LẤY THÔNG TIN NHÂN VIÊN THEO MÃ TÀI KHOẢN (Quan trọng cho Login)
        // Hàm này giúp bạn biết: "Tài khoản đang đăng nhập là Nhân viên nào?"
        public NhanVien GetNhanVienByMaTK(int maTK)
        {
            // Tìm nhân viên có MaTK khớp với tài khoản
            return db.NhanViens.FirstOrDefault(x => x.MaTK == maTK);
        }

        // 2. LẤY DANH SÁCH NHÂN VIÊN (Để hiển thị lên GridView Quản lý)
        public dynamic GetAllNhanVien()
        {
            // Kết hợp (Join) bảng NhanVien và TaiKhoan để lấy thêm Tên đăng nhập
            return db.NhanViens.Select(x => new
            {
                x.MaNV,
                x.TenNV,
                x.SoDienThoai,
                x.DiaChi,
                x.ChucVu,
                // Lấy thông tin từ bảng TaiKhoan liên kết
                TenDangNhap = x.TaiKhoan.TenDangNhap,
                QuyenHan = x.TaiKhoan.LoaiTK == 1 ? "Quản lý (Admin)" : "Nhân viên"
            }).ToList();
        }

        // 3. THÊM NHÂN VIÊN MỚI (Bao gồm tự tạo Tài khoản)
        // Vì SQL yêu cầu MaTK (Not Null), ta phải tạo Tài khoản trước -> Lấy ID -> Tạo Nhân viên
        public bool AddNhanVien(NhanVien nv, string username, string password, int loaiTK)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // Bước 1: Kiểm tra tên đăng nhập đã tồn tại chưa
                    if (db.TaiKhoans.Any(x => x.TenDangNhap == username))
                    {
                        return false; // Trùng tên đăng nhập
                    }

                    // Bước 2: Tạo Tài khoản mới
                    TaiKhoan newAcc = new TaiKhoan()
                    {
                        TenDangNhap = username,
                        MatKhau = password,
                        LoaiTK = loaiTK
                    };
                    db.TaiKhoans.Add(newAcc);
                    db.SaveChanges(); // Lưu để sinh MaTK tự động

                    // Bước 3: Gán MaTK vừa sinh ra cho Nhân Viên
                    nv.MaTK = newAcc.MaTK;

                    // Bước 4: Lưu Nhân Viên
                    db.NhanViens.Add(nv);
                    db.SaveChanges();

                    transaction.Commit(); // Thành công cả 2
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback(); // Có lỗi thì hủy cả 2
                    return false;
                }
            }
        }

        // 4. SỬA THÔNG TIN NHÂN VIÊN
        public bool UpdateNhanVien(NhanVien nvMoi)
        {
            try
            {
                var nvCu = db.NhanViens.Find(nvMoi.MaNV);
                if (nvCu == null) return false;

                // Cập nhật các trường thông tin
                nvCu.TenNV = nvMoi.TenNV;
                nvCu.SoDienThoai = nvMoi.SoDienThoai;
                nvCu.DiaChi = nvMoi.DiaChi;
                nvCu.ChucVu = nvMoi.ChucVu;

                // Lưu ý: Không sửa MaTK ở đây (thường tài khoản là cố định)

                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // 5. XÓA NHÂN VIÊN (Cần xóa cả Tài khoản liên quan)
        public bool DeleteNhanVien(int maNV)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var nv = db.NhanViens.Find(maNV);
                    if (nv == null) return false;

                    // Lấy MaTK trước khi xóa nhân viên
                    int maTK = nv.MaTK;
                    var tk = db.TaiKhoans.Find(maTK);

                    // Xóa Nhân Viên trước (do khóa ngoại trỏ từ NV sang TK)
                    db.NhanViens.Remove(nv);
                    db.SaveChanges();

                    // Xóa Tài Khoản sau
                    if (tk != null)
                    {
                        db.TaiKhoans.Remove(tk);
                        db.SaveChanges();
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }
    }
}
