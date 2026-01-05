using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DA_Coffee.DAL.Models;

namespace DA_Coffee.BUS
{
    public class DoanhThuDTO
    {
        public decimal TongThu { get; set; }
        public decimal TongChi { get; set; }
        public decimal LoiNhuan { get; set; }
        public int SoDonHang { get; set; }
    }

    public class DoanhThuNhanVienDTO
    {
        public string TenNhanVien { get; set; }
        public int SoDonBan { get; set; }
        public decimal TongDoanhThu { get; set; }
    }

    public class TopMonDTO
    {
        public string TenMon { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DoanhThuMon { get; set; }
    }

    public class StatisticalService
    {
        private Model1 db = new Model1();

        // 1. TỔNG QUAN (Card số liệu trên cùng)
        public DoanhThuDTO GetOverview(DateTime fromDate, DateTime toDate)
        {
            var start = fromDate.Date;
            var end = toDate.Date.AddDays(1).AddTicks(-1);

            decimal tongThu = db.HoaDons
                .Where(x => x.NgayTao >= start && x.NgayTao <= end)
                .Sum(x => x.TongTien) ?? 0;

            decimal tongChi = db.PhieuNhaps
                .Where(x => x.NgayNhap >= start && x.NgayNhap <= end)
                .Sum(x => x.TongTienNhap) ?? 0;

            int soDon = db.HoaDons
                .Count(x => x.NgayTao >= start && x.NgayTao <= end);

            // Sửa đoạn return này:
            return new DoanhThuDTO
            {
                TongThu = tongThu,
                TongChi = tongChi,
                LoiNhuan = tongThu - tongChi,
                SoDonHang = soDon
            };
        }

        // 2. SỬA HÀM: TOP 5 MÓN BÁN CHẠY NHẤT
        public List<TopMonDTO> GetTopProducts(DateTime fromDate, DateTime toDate)
        {
            var start = fromDate.Date;
            var end = toDate.Date.AddDays(1).AddTicks(-1);

            return db.ChiTietHoaDons
                .Where(x => x.HoaDon.NgayTao >= start && x.HoaDon.NgayTao <= end)
                .GroupBy(x => x.ThucUong.TenMon)
                .Select(g => new TopMonDTO // Dùng DTO cụ thể
                {
                    TenMon = g.Key,
                    SoLuongBan = g.Sum(x => x.SoLuong),
                    DoanhThuMon = g.Sum(x => x.SoLuong * x.DonGia) ?? 0
                })
                .OrderByDescending(x => x.SoLuongBan)
                .Take(5)
                .ToList();
        }

        // 3. SỬA HÀM: THỐNG KÊ DOANH THU THEO NHÂN VIÊN
        public List<DoanhThuNhanVienDTO> GetRevenueByEmployee(DateTime fromDate, DateTime toDate)
        {
            var start = fromDate.Date;
            var end = toDate.Date.AddDays(1).AddTicks(-1);

            return db.HoaDons
                .Where(x => x.NgayTao >= start && x.NgayTao <= end)
                .GroupBy(x => x.NhanVien.TenNV)
                .Select(g => new DoanhThuNhanVienDTO // Dùng DTO cụ thể
                {
                    TenNhanVien = g.Key ?? "Không rõ",
                    SoDonBan = g.Count(),
                    TongDoanhThu = g.Sum(x => x.TongTien) ?? 0
                })
                .OrderByDescending(x => x.TongDoanhThu)
                .ToList();
        }
    }
}

