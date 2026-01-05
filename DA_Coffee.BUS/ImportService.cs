using DA_Coffee.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA_Coffee.BUS
{
    public class ImportService
    {
        private Model1 db = new Model1();

        // 1. Lấy danh sách nguyên liệu để đổ vào ComboBox
        public List<NguyenLieu> GetAllNguyenLieu()
        {
            return db.NguyenLieux.ToList();
        }

        // 2. TẠO PHIẾU NHẬP & CẬP NHẬT KHO (Quan trọng)
        public bool CreatePhieuNhap(List<ChiTietPhieuNhap> listChiTiet)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // Bước A: Tính tổng tiền phiếu nhập
                    decimal tongTien = listChiTiet.Sum(x => x.SoLuongNhap * x.DonGiaNhap);

                    // Bước B: Tạo Phiếu Nhập (Header)
                    PhieuNhap pn = new PhieuNhap()
                    {
                        NgayNhap = DateTime.Now,
                        TongTienNhap = tongTien
                        // Lưu ý: SQL của bạn chưa có MaNV, nếu có thì gán thêm Session.CurrentEmployeeID vào đây
                    };

                    db.PhieuNhaps.Add(pn);
                    db.SaveChanges(); // Lưu để sinh MaPN tự động

                    // Bước C: Xử lý từng chi tiết & Cập nhật kho
                    foreach (var item in listChiTiet)
                    {
                        // 1. Gán MaPN vừa sinh ra cho chi tiết
                        item.MaPN = pn.MaPN;
                        db.ChiTietPhieuNhaps.Add(item);

                        // 2. Tìm nguyên liệu trong kho để cập nhật
                        var nl = db.NguyenLieux.Find(item.MaNL);
                        if (nl != null)
                        {
                            // Tăng tồn kho
                            decimal tonCu = nl.KhoiLuongTon ?? 0;
                            nl.KhoiLuongTon = tonCu + item.SoLuongNhap;

                            // Cập nhật giá nhập mới nhất (để lần sau tham khảo)
                            nl.GiaNhap = item.DonGiaNhap;
                        }
                    }

                    db.SaveChanges(); // Lưu tất cả thay đổi
                    transaction.Commit(); // Xác nhận thành công
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback(); // Có lỗi thì hoàn tác sạch sẽ
                    return false;
                }
            }
        }
    }
}
