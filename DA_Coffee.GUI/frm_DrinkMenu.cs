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
    public partial class frm_DrinkMenu : Form
    {
        private ProductService prodService = new ProductService();
        private CategoryService cateService = new CategoryService();
        private int currentMaMon = -1; // Lưu mã món đang chọn bên trái
        private bool isEditingRecipe = false; // Trạng thái có đang sửa công thức không

        // List tạm để lưu công thức trên Grid Phải trước khi bấm Lưu
        private DataTable dtRecipe;
        public frm_DrinkMenu()
        {
            InitializeComponent();
            InitRecipeTable();
        }

        // Tạo cấu trúc bảng tạm cho Grid Phải
        void InitRecipeTable()
        {
            dtRecipe = new DataTable();
            dtRecipe.Columns.Add("MaNL", typeof(int));
            dtRecipe.Columns.Add("TenNguyenLieu", typeof(string));
            dtRecipe.Columns.Add("HamLuong", typeof(decimal));
            dtRecipe.Columns.Add("DonViTinh", typeof(string));
        }

        // Sự kiện Load Form
        private void frm_DrinkMenu_Load(object sender, EventArgs e)
        {
            LoadDataLeft();
            LoadComboBoxes();
            ToggleRightPanel(false); // Mặc định khóa bên phải
            lblCurrentDrink.Text = "Chưa chọn món";
            StyleDataGridView(dgvDrink);
            StyleDataGridView(dgvRecipes);
        }

        // Load dữ liệu cho dgvDrink
        void LoadDataLeft()
        {
            dgvDrink.DataSource = prodService.GetAllProductsDTO();
            
        }

        //Load dữ liệu cho 2 combobox
        void LoadComboBoxes()
        {
            // Cbb Loại Thức Uống (Trái)
            cmbCategory.DataSource = cateService.GetAllCategories();
            cmbCategory.DisplayMember = "TenDM";
            cmbCategory.ValueMember = "MaDM";

            // Cbb Nguyên Liệu (Phải)
            cmbMaterial.DataSource = prodService.GetAllIngredients();
            cmbMaterial.DisplayMember = "TenNL";
            cmbMaterial.ValueMember = "MaNL";
        }

        // Sự kiện thoát
        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Sự kiện bật nhóm công thức
        private void btnEnableRecipes_Click(object sender, EventArgs e)
        {
            grbRecipes.Enabled = true;
        }

        // Sự kiện đóng nhóm công thức
        private void button1_Click(object sender, EventArgs e)
        {
            // Close group box
            grbRecipes.Enabled = false;
        }

        // Sự kiện chọn dòng bên trái
        private void dgvDrink_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDrink.Rows[e.RowIndex];
                currentMaMon = Convert.ToInt32(row.Cells["MaMon"].Value);

                // 1. Đổ dữ liệu lên input Trái
                txtDrinkName.Text = row.Cells["TenMon"].Value.ToString();
                cmbCategory.SelectedValue = row.Cells["MaDM"].Value; // hoặc gán theo Text
                txtPrice.Text = row.Cells["GiaBan"].Value.ToString();

                // 2. Load Công thức sang Grid Phải (Chế độ xem)
                LoadRecipeToRightGrid(currentMaMon);

                // 3. Cập nhật label bên phải
                lblCurrentDrink.Text = txtDrinkName.Text;

                // Reset trạng thái sửa công thức
                ToggleRightPanel(false);
            }
        }

        // Hàm load công thức món vào Grid bên phải
        void LoadRecipeToRightGrid(int maMon)
        {
            dtRecipe.Clear();

            List<RecipesDTO> list = prodService.GetRecipeByProduct(maMon);

            foreach (RecipesDTO item in list)
            {
                dtRecipe.Rows.Add(item.MaNL, item.TenNguyenLieu, item.HamLuong, item.DonViTinh);
            }

            dgvRecipes.DataSource = dtRecipe;

            if (dgvRecipes.Columns["MaNL"] != null) dgvRecipes.Columns["MaNL"].Visible = false;
        }

        // Sự kiện thêm/sửa món
        private void btnAddDrink_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập liệu cơ bản
            if (string.IsNullOrWhiteSpace(txtDrinkName.Text)) return;

            ThucUong prod = new ThucUong()
            {
                TenMon = txtDrinkName.Text,
                MaDM = Convert.ToInt32(cmbCategory.SelectedValue),
                GiaBan = decimal.Parse(txtPrice.Text)
            };

            // Logic: Nếu currentMaMon = -1 hoặc muốn thêm mới -> Gọi Add
            // Ở đây tôi giả định bạn dùng nút này cho cả 2, ta check ID
            // Hoặc bạn có thể làm nút "Làm mới" để reset currentMaMon về -1

            bool success;
            if (currentMaMon == -1) // Thêm mới
            {
                success = prodService.AddProduct(prod);
            }
            else // Sửa
            {
                prod.MaMon = currentMaMon;
                success = prodService.UpdateProduct(prod);
            }

            if (success)
            {
                MessageBox.Show("Lưu món thành công!");
                LoadDataLeft();
                // Nếu là thêm mới, hãy xóa trắng bảng công thức đang hiển thị cũ đi
                if (currentMaMon == -1)
                {
                    dtRecipe.Clear();
                    lblCurrentDrink.Text = txtDrinkName.Text;
                }
            }
            else MessageBox.Show("Lỗi (có thể trùng tên).");
        }

        // Hàm bật/tắt vùng nhập liệu bên phải
        void ToggleRightPanel(bool enable)
        {
            isEditingRecipe = enable;
            cmbMaterial.Enabled = enable;
            txtVolume.Enabled = enable;
            btnAddMat.Enabled = enable;
            btnUpdateRecipes.Enabled = enable;

            // Nút "Sửa Công Thức" sẽ bị mờ đi khi đang sửa
            btnEditRecipes.Enabled = !enable;
        }

        // Sự kiện sửa công thức
        private void btnEditRecipes_Click(object sender, EventArgs e)
        {
            if (currentMaMon == -1)
            {
                MessageBox.Show("Vui lòng chọn món cần sửa công thức!");
                return;
            }

            ToggleRightPanel(true); // Bật sáng lên để nhập
            MessageBox.Show("Bây giờ bạn có thể thêm/bớt nguyên liệu ở bảng bên phải.");
        }

        // Sự kiện chọn nguyên liệu từ combobox
        private void cmbMaterial_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMaterial.SelectedItem != null)
            {
                NguyenLieu nl = (NguyenLieu)cmbMaterial.SelectedItem;
                lblUnit.Text = nl.DonViTinh;
            }
        }

        // Sự kiện thêm nguyên liệu vào công thức (Grid Phải)
        private void btnAddMat_Click(object sender, EventArgs e)
        {
            // 1. Lấy thông tin từ control
            if (cmbMaterial.SelectedValue == null) return;
            int maNL = (int)cmbMaterial.SelectedValue;
            string tenNL = cmbMaterial.Text;
            string donVi = lblUnit.Text;
            decimal hamLuong;

            if (!decimal.TryParse(txtVolume.Text, out hamLuong) || hamLuong <= 0)
            {
                MessageBox.Show("Hàm lượng phải là số dương!");
                return;
            }

            // 2. Kiểm tra xem nguyên liệu này đã có trong Grid chưa?
            DataRow existingRow = dtRecipe.AsEnumerable()
                                    .FirstOrDefault(r => r.Field<int>("MaNL") == maNL);

            if (existingRow != null)
            {
                // Nếu có rồi -> Cộng dồn hàm lượng (hoặc ghi đè tùy bạn)
                decimal cu = existingRow.Field<decimal>("HamLuong");
                existingRow.SetField("HamLuong", cu + hamLuong);
            }
            else
            {
                // Chưa có -> Thêm dòng mới vào DataTable -> Grid tự hiện
                dtRecipe.Rows.Add(maNL, tenNL, hamLuong, donVi);
            }
        }

        // Sự kiện lưu công thức xuống DB
        private void btnUpdateRecipes_Click(object sender, EventArgs e)
        {
            // Chuyển đổi dữ liệu từ DataTable (trên Grid) thành List<CongThuc> để gửi xuống DB
            List<CongThuc> listToSave = new List<CongThuc>();

            foreach (DataRow row in dtRecipe.Rows)
            {
                listToSave.Add(new CongThuc()
                {
                    MaMon = currentMaMon, // Món đang chọn
                    MaNL = (int)row["MaNL"],
                    HamLuongSuDung = (decimal)row["HamLuong"]
                });
            }

            // Gọi BUS lưu
            if (prodService.SaveRecipe(currentMaMon, listToSave))
            {
                MessageBox.Show("Lưu công thức thành công!");
                ToggleRightPanel(false); // Khóa lại
            }
            else
            {
                MessageBox.Show("Lỗi khi lưu công thức.");
            }
        }

        // Tìm kiếm món theo tên
        private void btnFindDrink_Click(object sender, EventArgs e)
        {
            string keyword = txtDrinkName.Text.Trim(); // Lấy từ khóa từ ô nhập tên

            if (string.IsNullOrEmpty(keyword))
            {
                // Nếu ô trống -> Load lại tất cả (coi như làm mới)
                LoadDataLeft();
            }
            else
            {
                // Nếu có chữ -> Gọi hàm tìm kiếm
                dgvDrink.DataSource = prodService.SearchProducts(keyword);
            }
        }

        // Sự kiện xóa món
        private void btnDeleteDrink_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đã chọn món chưa
            if (currentMaMon == -1)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi xác nhận (Rất quan trọng vì xóa là mất hết công thức)
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa món '{txtDrinkName.Text}' không?\n\nLƯU Ý: Toàn bộ công thức pha chế của món này cũng sẽ bị xóa vĩnh viễn!",
                "Cảnh báo xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Error);

            if (result == DialogResult.Yes)
            {
                // 3. Gọi BUS thực hiện xóa
                if (prodService.DeleteProduct(currentMaMon))
                {
                    MessageBox.Show("Đã xóa món và công thức thành công!");

                    // 4. Cập nhật lại giao diện
                    LoadDataLeft();     // Tải lại danh sách món

                    // Xóa trắng các ô nhập liệu bên trái
                    currentMaMon = -1;
                    txtDrinkName.Text = "";
                    txtPrice.Text = "";
                    cmbCategory.SelectedIndex = -1;

                    // Xóa trắng bảng công thức bên phải luôn
                    dtRecipe.Clear();
                    dgvRecipes.DataSource = dtRecipe;
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Có thể do lỗi kết nối hoặc món này đã có trong Hóa đơn lịch sử.", "Lỗi");
                }
            }
        }

        // Sự kiện xóa nguyên liệu khỏi công thức (Grid Phải)
        private void btnDeleteMat_Click(object sender, EventArgs e)
        {
            if (dgvRecipes.CurrentRow == null || dgvRecipes.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng click chọn vào dòng nguyên liệu cần xóa!", "Thông báo");
                return;
            }

            try
            {
                // Lưu ý: Cột MaNL bị ẩn nhưng vẫn lấy được giá trị
                var cellValue = dgvRecipes.CurrentRow.Cells["MaNL"].Value;

                if (cellValue == null) return; // Phòng trường hợp click vào dòng trống cuối cùng

                int maNLCanXoa = Convert.ToInt32(cellValue);

                // Xóa trong DataTable (dtRecipe)
                DataRow rowToDelete = dtRecipe.AsEnumerable()
                                        .FirstOrDefault(r => r.Field<int>("MaNL") == maNLCanXoa);

                if (rowToDelete != null)
                {
                    dtRecipe.Rows.Remove(rowToDelete);
                    // Không cần MessageBox gây phiền, xóa xong grid tự cập nhật là user biết
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa dòng: " + ex.Message);
            }
        }

        // Sự kiện làm mới danh sách món
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDataLeft();
            // Reset các ô nhập liệu bên trái
            currentMaMon = -1;
            txtDrinkName.Text = "";
            txtPrice.Text = "";
            cmbCategory.SelectedIndex = -1;
            // Xóa trắng bảng công thức bên phải luôn
            dtRecipe.Clear();
            dgvRecipes.DataSource = dtRecipe;
            lblCurrentDrink.Text = "Chưa chọn món";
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
