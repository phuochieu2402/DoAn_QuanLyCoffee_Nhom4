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

namespace Mainmenu
{
    public partial class frm_loginDrink : Form
    {
        private AccountService accService = new AccountService();
        public bool IsAuthorized { get; private set; } = false;
        public frm_loginDrink()
        {
            InitializeComponent();
        }

        // Xử lý sự kiện Load của form
        private void frm_loginDrink_Load(object sender, EventArgs e)
        {
            // Để đây cho dễ test
            txtUser.Text = "phuochieu";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // Kiểm tra đăng nhập
            int role = accService.CheckLogin(txtUser.Text, txtPass.Text);

            if (role == 1) // 1 là Admin (Chỉ Admin mới có quyền duyệt xóa)
            {
                MessageBox.Show("Xác thực quyền quản lý thành công!", "Thông báo");
                this.DialogResult = DialogResult.OK; // Báo về form cha là "OK"
                this.Close();
            }
            else if (role == 0)
            {
                MessageBox.Show("Tài khoản này là Nhân viên, không có quyền xóa!", "Từ chối");
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Báo về form cha là "Hủy"
            this.Close();
        }
    }
}
