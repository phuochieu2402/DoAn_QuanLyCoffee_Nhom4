namespace DA_Coffee.DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    [Table("PhieuNhap")]
    public partial class PhieuNhap
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PhieuNhap()
        {
            // Khởi tạo danh sách chi tiết để tránh lỗi Null khi thao tác
            ChiTietPhieuNhaps = new HashSet<ChiTietPhieuNhap>();

            // Set mặc định thời gian là hiện tại (giống DEFAULT GETDATE() trong SQL)
            NgayNhap = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaPN { get; set; }

        public DateTime? NgayNhap { get; set; }

        public decimal? TongTienNhap { get; set; }

        // Navigation Property: Một phiếu nhập có nhiều chi tiết
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
    }
}
