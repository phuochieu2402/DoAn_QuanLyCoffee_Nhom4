using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA_Coffee.BUS
{
    public static class Session
    {
        // 1. Thông tin nhân viên
        public static int CurrentEmployeeID { get; set; } = -1; // Mặc định -1 (chưa có)
        public static string CurrentEmployeeName { get; set; } = "";

        // 2. Ca làm việc
        public static string CurrentShift { get; set; } = "";

        // 3. Quyền hạn (Admin/Staff)
        public static bool IsAdmin { get; set; } = false;

        // Hàm xóa session khi Đăng xuất
        public static void Logout()
        {
            CurrentEmployeeID = -1;
            CurrentEmployeeName = "";
            CurrentShift = "";
            IsAdmin = false;
        }
    }
}
