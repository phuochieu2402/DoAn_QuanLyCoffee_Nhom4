namespace DA_Coffee.DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ChiTietHoaDon")]
    public partial class ChiTietHoaDon
    {
        [Key]
        public int MaCTHD { get; set; }

        public int MaHD { get; set; }

        public int MaMon { get; set; }

        public int SoLuong { get; set; }

        public decimal? DonGia { get; set; }

        public virtual ThucUong ThucUong { get; set; }

        public virtual HoaDon HoaDon { get; set; }
    }
}
