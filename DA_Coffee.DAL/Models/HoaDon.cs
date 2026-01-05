namespace DA_Coffee.DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HoaDon")]
    public partial class HoaDon
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public HoaDon()
        {
            ChiTietHoaDons = new HashSet<ChiTietHoaDon>();
        }

        [Key]
        public int MaHD { get; set; }

        public DateTime? NgayTao { get; set; }

        [StringLength(100)]
        public string TenKhachHang { get; set; }

        public int? GiamGia { get; set; }

        public decimal? TongTien { get; set; }

        public int? MaKH { get; set; }

        // --- CÁC PH?N M?I THÊM VÀO ---

        // 1. Thêm MaNV (L?u ý: SQL ?? NOT NULL nên dùng 'int', không dùng 'int?')
        public int MaNV { get; set; }

        // 2. Thêm CaLam
        [StringLength(20)]
        public string CaLam { get; set; }

        // -----------------------------

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }

        // Liên k?t c? v?i Khách Hàng
        [ForeignKey("MaKH")] // G?n rõ khóa ngo?i cho ch?c ch?n
        public virtual KhachHang KhachHang { get; set; }

        // --- LIÊN K?T M?I V?I NHÂN VIÊN ---
        [ForeignKey("MaNV")] // Ch? ??nh rõ MaNV là khóa ngo?i tr? t?i class NhanVien
        public virtual NhanVien NhanVien { get; set; }
    }
}
