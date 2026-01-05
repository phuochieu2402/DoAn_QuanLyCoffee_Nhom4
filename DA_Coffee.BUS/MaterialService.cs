using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DA_Coffee.DAL.Models;

namespace DA_Coffee.BUS
{
    public class MaterialService
    {
        private Model1 db = new Model1();

        // 1. Lấy danh sách nguyên liệu
        public List<NguyenLieu> GetAllMaterials()
        {
            return db.NguyenLieux.ToList();
        }



        // 2. Tìm kiếm nguyên liệu (theo tên)
        public List<NguyenLieu> Search(string keyword)
        {
            return db.NguyenLieux.Where(x => x.TenNL.Contains(keyword)).ToList();
        }

        // 3. Thêm nguyên liệu mới
        // Lưu ý: Khi tạo mới, Tồn kho mặc định là 0. Muốn có hàng phải vào Form Nhập Hàng.
        public bool Add(NguyenLieu nl)
        {
            try
            {
                if (db.NguyenLieux.Any(x => x.TenNL == nl.TenNL)) return false; // Trùng tên

                nl.KhoiLuongTon = 0; // Mặc định chưa có hàng
                db.NguyenLieux.Add(nl);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        // 4. Cập nhật thông tin (Tên, Đơn vị, Giá nhập chuẩn)
        // KHÔNG cho phép sửa Tồn Kho ở đây (Tránh gian lận kho)
        public bool Update(NguyenLieu nlMoi)
        {
            try
            {
                var nlCu = db.NguyenLieux.Find(nlMoi.MaNL);
                if (nlCu == null) return false;

                nlCu.TenNL = nlMoi.TenNL;
                nlCu.DonViTinh = nlMoi.DonViTinh;
                nlCu.GiaNhap = nlMoi.GiaNhap;
                // Không gán KhoiLuongTon ở đây

                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        //5. Lấy danh sách đơn vị tính (không trùng)
        public List<string> GetAllUnits()
        {
            return db.NguyenLieux.Select(x => x.DonViTinh).Distinct().ToList();
        }
    }
}
