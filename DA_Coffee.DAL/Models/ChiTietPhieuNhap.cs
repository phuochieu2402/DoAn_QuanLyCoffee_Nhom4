namespace DA_Coffee.DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    [Table("ChiTietPhieuNhap")]
    public partial class ChiTietPhieuNhap
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaCTPN { get; set; }

        // Khóa ngoại trỏ về PhieuNhap
        public int MaPN { get; set; }

        // Khóa ngoại trỏ về NguyenLieu
        public int MaNL { get; set; }

        public decimal SoLuongNhap { get; set; }

        public decimal DonGiaNhap { get; set; }

        // Navigation Properties (Quan hệ)

        // Liên kết ngược về PhieuNhap
        [ForeignKey("MaPN")]
        public virtual PhieuNhap PhieuNhap { get; set; }

        // Liên kết sang NguyenLieu (Class này bạn đã có trong DAL)
        [ForeignKey("MaNL")]
        public virtual NguyenLieu NguyenLieu { get; set; }
    }
}
