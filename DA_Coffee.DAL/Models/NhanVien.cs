namespace DA_Coffee.DAL.Models
{
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;       // Dùng cho [Key], [Required], [StringLength]
using System.ComponentModel.DataAnnotations.Schema; // Dùng cho [Table], [ForeignKey]

        [Table("NhanVien")]
        public partial class NhanVien
        {
            [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
            public NhanVien()
            {
                // Khởi tạo HashSet để tránh lỗi NullReference khi gọi danh sách hóa đơn
                HoaDons = new HashSet<HoaDon>();
            }

            // 1. Khóa chính (Primary Key)
            [Key]
            public int MaNV { get; set; }

            // 2. Tên nhân viên (NOT NULL, NVARCHAR(100))
            [Required] // Bắt buộc nhập
            [StringLength(100)]
            public string TenNV { get; set; }

            // 3. Số điện thoại (VARCHAR(20))
            // Lưu ý: SQL là VARCHAR (không dấu), C# là string (Unicode). 
            // EF tự hiểu, nhưng nếu kỹ tính có thể thêm [Column(TypeName = "varchar")]
            [StringLength(20)]
            public string SoDienThoai { get; set; }

            // 4. Địa chỉ (NVARCHAR(200))
            [StringLength(200)]
            public string DiaChi { get; set; }

            // 5. Chức vụ (NVARCHAR(50))
            [StringLength(50)]
            public string ChucVu { get; set; }

            // --- PHẦN QUAN TRỌNG: LIÊN KẾT TÀI KHOẢN ---

            // 6. Khóa ngoại trỏ đến bảng TaiKhoan (INT NOT NULL)
            public int MaTK { get; set; }

            // 7. Thuộc tính điều hướng sang TaiKhoan
            // [ForeignKey("MaTK")] báo cho EF biết MaTK ở dòng trên là khóa ngoại của object này
            [ForeignKey("MaTK")]
            public virtual TaiKhoan TaiKhoan { get; set; }

            // --- PHẦN LIÊN KẾT VỚI HÓA ĐƠN (Đã làm ở bước trước) ---

            // 8. Một nhân viên có thể lập nhiều hóa đơn
            [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
            public virtual ICollection<HoaDon> HoaDons { get; set; }
        }
    }

