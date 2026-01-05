using DA_Coffee.BUS;
using DA_Coffee.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mainmenu
{
    public partial class frm_mainmenu : Form
    {      
        List<CartItem> shoppingCart = new List<CartItem>();
        private readonly ProductService productService = new ProductService();
        private readonly CategoryService categoryService = new CategoryService();
        
        CustomerService customerService = new CustomerService();
        private KhachHang currentCustomer = null; // Khách hàng hiện tại (null = vãng lai)
        private int currentDiscount = 0;          // % Giảm giá (0 hoặc 5)
        private int selectedFoodIdToDelete = -1; // Lưu ID món đang chọn để xóa

        public frm_mainmenu()
        {
            InitializeComponent();

        }

        // Sự kiện Load Form
        private void frm_mainmenu_Load(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ Session đắp lên giao diện
            lblStaffName.Text = "Xin Chào: " + Session.CurrentEmployeeName;
            lblShift.Text = "Ca trực: " + Session.CurrentShift;
            lblPrivilege.Text = "Chức vụ: " + (Session.IsAdmin ? "Quản lý" : "Nhân viên");
            LoadCategory();
            if (!Session.IsAdmin)
            {
                //Ẩn các chức năng quản lý dành cho nhân viên
                toolStripMaterial.Visible = false;
                toolStripDrinkMenu.Visible = false;
                toolStripRevenue.Visible = false;
                toolStripImport.Visible = false;
                quảnLýTàiKhoảnToolStripMenuItem.Visible = false;
            }

            StyleDataGridView(dgvBill);
        }

        //Load danh mục món uống lên ComboBox
        private void LoadCategory()
        {
            try
            {
                List<DanhMuc> listCategory = categoryService.GetAllCategories();

                cmbCategory.DataSource = listCategory;

                cmbCategory.DisplayMember = "TenDM"; // Tên cột hiển thị (phải trùng khớp DB)
                cmbCategory.ValueMember = "MaDM";    // Tên cột giá trị ngầm
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục: " + ex.Message);
            }
        }

        //Đăng nhập chỉnh sửa nguyên liệu
        private void toolStripMaterial_Click(object sender, EventArgs e)
        {
            frm_material material = new frm_material();
            material.ShowDialog();

        }


        //Đăng nhập chỉnh sửa menu đồ uống
        private void toolStripDrinkMenu_Click(object sender, EventArgs e)
        {

            frm_DrinkMenu drinkMenu = new frm_DrinkMenu();
            drinkMenu.ShowDialog();
               
        }

        //Xem lịch sử hóa đơn
        private void toolStripBillHistory_Click(object sender, EventArgs e)
        {
            frm_billHistory billHistory = new frm_billHistory();
            billHistory.ShowDialog();
        }

        // Thoát
        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Quản lý khách hàng thân thiết
        private void toolStripCustomer_Click(object sender, EventArgs e)
        {
            frm_Customer customer = new frm_Customer();
            customer.ShowDialog();
        }

        // Sự kiện khi chọn 1 danh mục món uống
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = sender as ComboBox;

            if (cb.SelectedValue == null) return;

            try
            {
                int idDanhMuc;
                bool isInt = int.TryParse(cb.SelectedValue.ToString(), out idDanhMuc);

                if (isInt)
                {
                    LoadFoodListByCategoryID(idDanhMuc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        // Load danh sách món uống theo danh mục lên ComboBox
        private void LoadFoodListByCategoryID(int id)
        {
            List<ThucUong> listFood = productService.GetProductsByCategory(id);

            cmbDrink.DataSource = listFood;

            cmbDrink.DisplayMember = "TenMon"; // Tên cột hiển thị
            cmbDrink.ValueMember = "MaMon";    // Tên cột giá trị ngầm (quan trọng cho việc Thêm món sau này)

            if (listFood.Count == 0)
            {
                cmbDrink.Text = "(Không có món)";
                cmbDrink.Enabled = false;
            }
            else
            {
                cmbDrink.Enabled = true;
            }
        }

        // Xử lý nút Thêm món vào hóa đơn
        private void btnAddBill_Click(object sender, EventArgs e)
        {
            // 1. Lấy món đang chọn từ ComboBox (Ép kiểu về Entity của DAL)
            ThucUong selectedFood = cmbDrink.SelectedItem as ThucUong;

            // 2. Lấy số lượng từ NumericUpDown
            int quantity = (int)NmCount.Value;

            // VALIDATION (Kiểm tra dữ liệu đầu vào)
            if (selectedFood == null)
            {
                MessageBox.Show("Vui lòng chọn món uống!", "Thông báo");
                return;
            }
            if (quantity <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0!", "Thông báo");
                return;
            }

            // 3. GỌI BUS KIỂM TRA KHO (Bước quan trọng)
            if (!productService.CheckInventory(selectedFood.MaMon, quantity))
            {
                MessageBox.Show($"Món '{selectedFood.TenMon}' không đủ nguyên liệu trong kho!", "Hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra xem món này đã có trong lưới chưa
            var itemInCart = shoppingCart.FirstOrDefault(x => x.MaMon == selectedFood.MaMon);

            if (itemInCart != null)
            {
                // TRƯỜNG HỢP 1: Món đã có -> Cộng dồn số lượng
                // (Bạn có thể check kho lại lần nữa cho tổng số lượng mới nếu muốn chặt chẽ hơn)
                itemInCart.SoLuong += quantity;
            }
            else
            {
                // TRƯỜNG HỢP 2: Món chưa có -> Thêm mới
                CartItem newItem = new CartItem()
                {
                    MaMon = selectedFood.MaMon,
                    TenMon = selectedFood.TenMon,
                    SoLuong = quantity,
                    DonGia = (decimal)selectedFood.GiaBan
                };
                shoppingCart.Add(newItem);
            }

            // 5. CẬP NHẬT GIAO DIỆN
            RenderCart();

            // Reset số lượng về 1 cho lần chọn sau
            NmCount.Value = 1;
        }

        // Hàm vẽ lại DataGridView
        private void RenderCart()
        {
            dgvBill.DataSource = null;
            dgvBill.DataSource = shoppingCart;

            SetupGridView();
            btndeleteBILL.Enabled = false; 
            CalculateTotal();
        }

        // Hàm định dạng hiển thị cho DataGridView
        private void SetupGridView()
        {
            // Ẩn cột Mã món (không cần cho khách xem)
            if (dgvBill.Columns["MaMon"] != null) dgvBill.Columns["MaMon"].Visible = false;

            // Đổi tên tiêu đề cột cho đẹp
            if (dgvBill.Columns["TenMon"] != null) dgvBill.Columns["TenMon"].HeaderText = "Nước uống";
            if (dgvBill.Columns["SoLuong"] != null) dgvBill.Columns["SoLuong"].HeaderText = "Số lượng";
            if (dgvBill.Columns["DonGia"] != null)
            {
                dgvBill.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvBill.Columns["DonGia"].DefaultCellStyle.Format = "N0"; // Định dạng tiền 20,000
            }
            if (dgvBill.Columns["ThanhTien"] != null)
            {
                dgvBill.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvBill.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
        }

        // Xử lý nút Tìm khách hàng thân thiết
        private void btnFind_Click(object sender, EventArgs e)
        {
            // ... Code validation SĐT ...
            string phone = txtPhoneNumber.Text.Trim();
            KhachHang foundCust = customerService.GetCustomerByPhoneExact(phone);

            if (foundCust != null)
            {
                currentCustomer = foundCust;
                txtStatus.Text = foundCust.TenKhach;
            }
            else
            {
                currentCustomer = null;
                txtStatus.Text = "Khách Vãng Lai";
            }

            // QUAN TRỌNG: Khi vừa tìm khách xong, chưa bấm Áp Dụng -> Reset giảm giá về 0
            currentDiscount = 0;

            // Tính lại tiền (để Label Sau Giảm quay về trạng thái mặc định)
            CalculateTotal();
        }

        // Xử lý nút Áp dụng giảm giá
        private void btnApply_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem giỏ hàng có gì không đã
            if (shoppingCart.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn món trước!", "Thông báo");
                return;
            }

            if (currentCustomer != null)
            {
                // TRƯỜNG HỢP 1: TÌM THẤY KHÁCH
                currentDiscount = 5; // Set giảm 5%
                MessageBox.Show($"Đã áp dụng giảm giá 5% cho khách hàng {currentCustomer.TenKhach}!", "Thành công");

                CalculateTotal(); // Tính lại tiền ngay
            }
            else
            {
                // TRƯỜNG HỢP 2: KHÁCH VÃNG LAI (Không tìm thấy)
                currentDiscount = 0;

                // Yêu cầu của bạn: Hiện chữ "Không Áp Dụng"
                lblDiscount.Text = "Không Áp Dụng";
                lblDiscount.ForeColor = System.Drawing.Color.DimGray;

                MessageBox.Show("Khách vãng lai không được áp dụng giảm giá!", "Thông báo");
            }
        }

        // Hàm tính tổng tiền và hiển thị ra Label
        private void CalculateTotal()
        {
            
            decimal tongTienGoc = 0;
            if (shoppingCart != null && shoppingCart.Count > 0)
            {
                tongTienGoc = shoppingCart.Sum(x => x.ThanhTien);
            }

            
            lblTotal.Text = tongTienGoc.ToString("N0") + " VNĐ";
            lblTotal.Tag = tongTienGoc; 

            
            decimal tongThanhToan = tongTienGoc; // Mặc định là giá gốc

            if (currentDiscount > 0)
            {
                // TRƯỜNG HỢP A: Có giảm giá (Đã tìm được khách + Đã bấm Áp Dụng)
                decimal tienGiam = (tongTienGoc * currentDiscount) / 100;
                tongThanhToan = tongTienGoc - tienGiam;

                lblDiscount.Text = tongThanhToan.ToString("N0") + " VNĐ";
                lblDiscount.ForeColor = System.Drawing.Color.Red; // Màu đỏ cho nổi bật
            }
            else
            {
                // TRƯỜNG HỢP B: Không giảm giá
                lblDiscount.Text = "Không Áp Dụng";
                lblDiscount.ForeColor = System.Drawing.Color.Black;
            }
        }

        // Xử lý nút Thanh Toán
        private void btnpayBill_Click(object sender, EventArgs e)
        {
            if (shoppingCart.Count == 0) return;

            decimal tongTienGoc = shoppingCart.Sum(x => x.ThanhTien);
            decimal tongThanhToan = tongTienGoc;

            if (currentCustomer != null && currentDiscount > 0)
            {
                tongThanhToan = tongTienGoc * (100 - currentDiscount) / 100;
            }
            else
            {
                currentDiscount = 0;
                tongThanhToan = tongTienGoc;
            }

            int? maKH = currentCustomer?.MaKH;


            // Lấy Ca làm việc thực tế từ lúc Đăng nhập
            string caLamHienTai = Session.CurrentShift;

            // Trường hợp chạy debug không có ca làm việc
            if (string.IsNullOrEmpty(caLamHienTai))
            {
                caLamHienTai = "Ca Tự Do (Debug)";
            }

            // Lấy Mã nhân viên thực tế đang đăng nhập
            int maNVHienTai = Session.CurrentEmployeeID;

            // Trường hợp chạy debug không có nv đăng nhập
            if (maNVHienTai == -1)
            {
                maNVHienTai = 1;
                MessageBox.Show("Cảnh báo: Bạn đang bán hàng mà chưa Đăng nhập đúng quy trình!", "Debug Mode");
            }

            // 3. GỌI BUS
            BillService billService = new BillService();

            if (billService.Checkout(shoppingCart, maKH, maNVHienTai, caLamHienTai, currentDiscount, tongThanhToan))
            {
                MessageBox.Show($"Thanh toán thành công!\nTổng tiền: {tongThanhToan:N0} VNĐ", "Thông báo");

                // Reset giao diện sau khi thanh toán 
                shoppingCart.Clear();
                RenderCart();
                currentCustomer = null;
                currentDiscount = 0;
                txtPhoneNumber.Text = "";
                txtStatus.Text = "Khách Vãng Lai";

                lblTotal.Text = "...";
                lblDiscount.Text = "0 VNĐ";

                // In hóa đơn nếu người dùng đồng ý
                DialogResult hoiIn = MessageBox.Show(
                    "Thanh toán thành công! Bạn có muốn in hóa đơn không?",
                    "In Hóa Đơn",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (hoiIn == DialogResult.Yes)
                {
                    // Lấy ID hóa đơn vừa tạo (Cái mới nhất)
                    // Cách đơn giản nhất: Lấy Max(MaHD)
                    // Hoặc chuẩn hơn: Hàm Checkout trả về int MaHD thay vì bool (bạn có thể tự sửa BUS sau)

                    // Tạm thời lấy đơn mới nhất vừa tạo:
                    using (var dbTemp = new Model1())
                    {
                        int newID = dbTemp.HoaDons.Max(x => x.MaHD);

                        InvoicePrinter printer = new InvoicePrinter();
                        printer.Print(newID);
                    }
                }
            }
            else
            {
                MessageBox.Show("Thanh toán thất bại! Vui lòng kiểm tra lại kết nối Database.", "Lỗi");
            }
        }

        // Xử lý khi click vào 1 dòng trong DataGridView
        private void dgvBill_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < shoppingCart.Count)
            {
                btndeleteBILL.Enabled = true;
                if (dgvBill.Rows[e.RowIndex].Cells["MaMon"].Value != null)
                {
                    selectedFoodIdToDelete = (int)dgvBill.Rows[e.RowIndex].Cells["MaMon"].Value;
                }
            }
        }

        // Xử lý nút Xóa món khỏi hóa đơn
        private void btndeleteBILL_Click(object sender, EventArgs e)
        {
            if (selectedFoodIdToDelete == -1) return;

            // Tìm món trong giỏ hàng (RAM)
            var itemToRemove = shoppingCart.FirstOrDefault(x => x.MaMon == selectedFoodIdToDelete);

            if (itemToRemove != null)
            {
                // Hỏi xác nhận 
                DialogResult result = MessageBox.Show($"Bạn có muốn xóa món '{itemToRemove.TenMon}' khỏi giỏ hàng?",
                                                      "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Xóa khỏi List
                    shoppingCart.Remove(itemToRemove);

                    // Cập nhật lại giao diện
                    RenderCart();      // Vẽ lại Grid
                    CalculateTotal();  // Tính lại tổng tiền ngay lập tức

                    // Reset trạng thái nút Xóa
                    selectedFoodIdToDelete = -1;
                    btndeleteBILL.Enabled = false; 
                }
            }
        }

        //Mở Form doanh thu
        private void toolStripRevenue_Click(object sender, EventArgs e)
        {
            frm_Revenue revenue = new frm_Revenue ();
            revenue.ShowDialog();
        }

        // Mở Form quản lí nhân viên
        private void quảnLýTàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_StaffManager staffManager = new frm_StaffManager();
            staffManager.ShowDialog();
        }

        private void toolStripImport_Click(object sender, EventArgs e)
        { 
            frm_Import import = new frm_Import();
            import.ShowDialog();
        }

        // Hàm trang trí DataGridView dùng chung
        void StyleDataGridView(DataGridView dgv)
        {
            // 1. Màu nền xen kẽ (Zebra) cho dễ đọc
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.DefaultCellStyle.SelectionBackColor = Color.SeaGreen; // Màu khi chọn dòng
            dgv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgv.BackgroundColor = Color.White; // Màu nền chung của lưới

            // 2. Chỉnh Header (Tiêu đề cột)
            dgv.EnableHeadersVisualStyles = false; // Bắt buộc false mới chỉnh màu được
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(111, 78, 55); // Màu Nâu Cafe
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35; // Cao hơn cho thoáng

            // 3. Chỉnh dòng dữ liệu
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgv.RowTemplate.Height = 30; // Dòng cao thoáng hơn

            // 4. Ẩn cột đầu dòng xấu xí
            dgv.RowHeadersVisible = false;

            // 5. Chế độ chọn full dòng
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
    }
}


