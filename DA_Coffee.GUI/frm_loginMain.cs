using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DA_Coffee.BUS;
using DA_Coffee.DAL.Models;

namespace Mainmenu
{
    public partial class frm_loginMain : Form
    {
        private AccountService accountService = new AccountService();
        private StaffService staffService = new StaffService();
        public frm_loginMain()
        {
            InitializeComponent();
        }
        private void frm_loginMain_Load(object sender, EventArgs e)
        {
            SetupAutoComplete();
            AutoSelectShift();
        }

        //Tự động điền tên đăng nhập
        private void SetupAutoComplete()
        {
            try
            {
                List<string> listUsernames = accountService.GetAllUsernames();

                AutoCompleteStringCollection dataCollection = new AutoCompleteStringCollection();
                dataCollection.AddRange(listUsernames.ToArray());

                txtUser.AutoCompleteCustomSource = dataCollection;
                txtUser.AutoCompleteSource = AutoCompleteSource.CustomSource;

                txtUser.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); 
            }
        }

        // Hàm xử lý logic tự động chọn Ca làm
        private void AutoSelectShift()
        {
            int currentHour = DateTime.Now.Hour;

            // Quy ước: Trước 12h trưa là Ca Sáng, từ 12h trở đi là Ca Chiều
            if (currentHour < 12)
            {
                rbMorning.Checked = true;
            }
            else
            {
                rbAfternoon.Checked = true;
            }
        }
        //Xử lý sự kiện nút Đăng nhập
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!");
                return;
            }

            if (!rbMorning.Checked && !rbAfternoon.Checked)
            {
                MessageBox.Show("Vui lòng chọn Ca làm việc!");
                return;
            }

            int result = accountService.CheckLogin(txtUser.Text, txtPassword.Text);

            if (result == -1)
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
                return;
            }

            // Lưu Ca làm việc
            Session.CurrentShift = rbMorning.Checked ? "Sáng, Trưa" : "Chiều, Tối";

            // Lưu Quyền hạn
            Session.IsAdmin = (result == 1); // 1 là Admin

            // Tìm thông tin Nhân viên để lưu vào Session
            var tk = accountService.GetAccountByUsername(txtUser.Text);

            if (tk != null)
            {
                var nv = staffService.GetNhanVienByMaTK(tk.MaTK);

                if (nv != null)
                {
                    Session.CurrentEmployeeID = nv.MaNV;
                    Session.CurrentEmployeeName = nv.TenNV;
                }
                else
                {
                    // Trường hợp tài khoản Admin chạy bằng cơm (chưa có hồ sơ nhân viên)
                    Session.CurrentEmployeeID = 0;
                    Session.CurrentEmployeeName = "Quản trị viên (Chưa định danh)";
                }
            }
            MessageBox.Show($"Xin chào {Session.CurrentEmployeeName}!\nChúc bạn một ca làm việc vui vẻ.", "Đăng nhập thành công");

            frm_mainmenu mainmenu = new frm_mainmenu();
            this.Hide(); 
            mainmenu.ShowDialog(); 

            this.Show();
            txtPassword.Text = "";
            Session.Logout(); // Xóa session cũ
        }

        //Hiển thị mật khẩu
        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPass.Checked)
            {
                txtPassword.PasswordChar = '\0'; 
            }
            else
            {
                txtPassword.PasswordChar = '*'; 
            }
        }

        //Xử lý sự kiện nút Thoát
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
