using DA_Coffee.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA_Coffee.BUS
{
    public class RecipesDTO
    {
        public int MaNL { get; set; }
        public string TenNguyenLieu { get; set; }
        public decimal HamLuong { get; set; }
        public string DonViTinh { get; set; }
    }

    public class ProductService
    {
        private Model1 model = new Model1();

        // Lấy tất cả sản phẩm (đồ uống)
        public List<ThucUong> GetAllProducts()
        {
            return model.ThucUongs.ToList();
        }

        // Lấy sản phẩm theo danh mục
        public List<ThucUong> GetProductsByCategory(int cateID)
        {
            return model.ThucUongs.Where(p => p.MaDM == cateID).ToList();
        }

        // KIỂM TRA KHO 
        // Hàm này dùng để chặn nút "Thanh toán" hoặc "Thêm món" nếu hết hàng
        public bool CheckInventory(int foodId, int count)
        {
            var recipes = model.CongThucs.Where(x => x.MaMon == foodId).ToList();

            if (recipes.Count == 0) return true;

            foreach (var item in recipes)
            {
                var material = model.NguyenLieux.Find(item.MaNL);

                // Xử lý Null: Nếu KhoiLuongTon là null thì coi như bằng 0
                decimal tonKhoHienTai = material?.KhoiLuongTon ?? 0;

                // Kiểm tra
                if (material == null || tonKhoHienTai < (item.HamLuongSuDung * count))
                {
                    return false; // Không đủ hàng
                }
            }
            return true; // Đủ hàng
        }

        // TRỪ KHO (Hàm MỚI - Cần gọi khi Thanh toán thành công)
        // Hàm này sẽ trừ số lượng nguyên liệu thực tế trong model
        public void DeductInventory(int foodId, int count)
        {
            var recipes = model.CongThucs.Where(x => x.MaMon == foodId).ToList();

            foreach (var item in recipes)
            {
                var material = model.NguyenLieux.Find(item.MaNL);
                if (material != null)
                {
                    // Lấy giá trị hiện tại, nếu null thì là 0
                    decimal currentStock = material.KhoiLuongTon ?? 0;

                    // Trừ đi lượng đã dùng
                    material.KhoiLuongTon = currentStock - (item.HamLuongSuDung * count);
                }
            }
            model.SaveChanges(); // Lưu thay đổi xuống Database
        }

        // Lấy danh sách món (Kèm tên danh mục nếu cần)
        public dynamic GetAllProductsDTO()
        {
            return model.ThucUongs.Select(x => new
            {
                x.MaMon,
                x.TenMon,
                x.MaDM,
                TenDanhMuc = x.DanhMuc.TenDM, // Giả sử có bảng DanhMuc
                x.GiaBan
            }).ToList();
        }

        // Thêm Món Mới
        public bool AddProduct(ThucUong newProd)
        {
            try
            {
                if (model.ThucUongs.Any(x => x.TenMon == newProd.TenMon)) return false;
                model.ThucUongs.Add(newProd);
                model.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        // Sửa Món
        public bool UpdateProduct(ThucUong prod)
        {
            try
            {
                var existing = model.ThucUongs.Find(prod.MaMon);
                if (existing == null) return false;

                existing.TenMon = prod.TenMon;
                existing.MaDM = prod.MaDM;
                existing.GiaBan = prod.GiaBan;
                model.SaveChanges();
                return true;
            }
            catch { return false; }
        }

        // Xóa Món
        // (Cần xóa Công thức trước - Cascade Delete thủ công nếu SQL chưa set)
        public bool DeleteProduct(int maMon)
        {
            using (var transaction = model.Database.BeginTransaction())
            {
                try
                {
                    var recipes = model.CongThucs.Where(x => x.MaMon == maMon);
                    model.CongThucs.RemoveRange(recipes);

                    var prod = model.ThucUongs.Find(maMon);
                    model.ThucUongs.Remove(prod);

                    model.SaveChanges();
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

        // Lấy Công Thức của 1 món 
        public List<RecipesDTO> GetRecipeByProduct(int maMon)
        {
            return model.CongThucs.Where(x => x.MaMon == maMon)
                     .Select(x => new RecipesDTO // Sửa 'new { ... }' thành 'new CongThucDTO { ... }'
                     {
                         MaNL = x.MaNL,
                         TenNguyenLieu = x.NguyenLieu.TenNL,
                         HamLuong = x.HamLuongSuDung,
                         DonViTinh = x.NguyenLieu.DonViTinh
                     }).ToList();
        }

        // LƯU CÔNG THỨC (Quan trọng nhất)
        // Logic: Xóa hết công thức cũ của món này -> Thêm lại danh sách mới từ Grid
        public bool SaveRecipe(int maMon, List<CongThuc> listMoi)
        {
            using (var transaction = model.Database.BeginTransaction())
            {
                try
                {
                    // B1: Xóa công thức cũ
                    var oldRecipes = model.CongThucs.Where(x => x.MaMon == maMon);
                    model.CongThucs.RemoveRange(oldRecipes);
                    model.SaveChanges();

                    // B2: Thêm công thức mới
                    foreach (var item in listMoi)
                    {
                        item.MaMon = maMon; // Đảm bảo đúng mã món
                        model.CongThucs.Add(item);
                    }
                    model.SaveChanges();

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

        // Lấy danh sách nguyên liệu (cho ComboBox bên phải)
        public List<NguyenLieu> GetAllIngredients()
        {
            return model.NguyenLieux.ToList();
        }

        // Tìm kiếm món theo từ khóa
        public dynamic SearchProducts(string keyword)
        {
            // Tìm theo tên món, lấy cấu trúc dữ liệu giống hệt hàm GetAllProductsDTO
            return model.ThucUongs
                     .Where(x => x.TenMon.Contains(keyword))
                     .Select(x => new
                     {
                         x.MaMon,
                         x.TenMon,
                         x.MaDM,
                         TenDanhMuc = x.DanhMuc.TenDM,
                         x.GiaBan
                     }).ToList();
        }
    }
}