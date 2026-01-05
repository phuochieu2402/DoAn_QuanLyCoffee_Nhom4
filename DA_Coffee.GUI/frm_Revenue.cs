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
using System.Windows.Forms.DataVisualization.Charting;

namespace Mainmenu
{
    public partial class frm_Revenue : Form
    {
        private StatisticalService statService = new StatisticalService();
        public frm_Revenue()
        {
            InitializeComponent();
        }

        private void frm_doanhthu_Load(object sender, EventArgs e)
        {
            // Mặc định load thống kê tháng này
            DateTime now = DateTime.Now;
            dtpFromDate.Value = new DateTime(now.Year, now.Month, 1); // Đầu tháng
            dtpToDate.Value = now; // Hôm nay

            // Gọi nút thống kê luôn để hiện dữ liệu ban đầu
            btnStatistical_Click(null, null);
            // Trang trí DataGridView
            StyleDataGridView(dgvTopDrink);
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStatistical_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpFromDate.Value;
            DateTime denNgay = dtpToDate.Value;

            // 1. Hiển thị Tổng Quan (Dashboard)
            var overview = statService.GetOverview(tuNgay, denNgay);

            // Giả sử bạn có các Label tương ứng
            lblTotalRevenue.Text = string.Format("{0:N0} VNĐ", overview.TongThu);
            lblSpending.Text = string.Format("{0:N0} VNĐ", overview.TongChi);
            lblProfit.Text = string.Format("{0:N0} VNĐ", overview.LoiNhuan);
            lblTotal.Text = overview.SoDonHang.ToString() + " Đơn";

            // Đổi màu lợi nhuận: Âm thì đỏ, Dương thì xanh
            if (overview.LoiNhuan < 0) lblProfit.ForeColor = System.Drawing.Color.Red;
            else lblProfit.ForeColor = System.Drawing.Color.Green;

            // 2. Hiển thị Top Món (DataGridView)
            dgvTopDrink.DataSource = statService.GetTopProducts(tuNgay, denNgay);
            SetupGridTopMon();

            // 3. Vẽ biểu đồ Nhân Viên (Bonus)
            DrawChart(tuNgay, denNgay);
        }

        void SetupGridTopMon()
        {
            if (dgvTopDrink.Columns.Count > 0)
            {
                dgvTopDrink.Columns["TenMon"].HeaderText = "Tên Món";
                dgvTopDrink.Columns["SoLuongBan"].HeaderText = "Đã Bán (Ly)";
                dgvTopDrink.Columns["DoanhThuMon"].HeaderText = "Doanh Thu";
                dgvTopDrink.Columns["DoanhThuMon"].DefaultCellStyle.Format = "N0";
            }
        }

        void DrawChart(DateTime from, DateTime to)
        {
            // Lấy dữ liệu nhân viên
            var listNV = statService.GetRevenueByEmployee(from, to);

            // Xóa biểu đồ cũ
            chartRevenue.Series.Clear();
            chartRevenue.Titles.Clear();

            // Tạo Series mới (Kiểu cột)
            Series series = new Series("Doanh Thu");
            series.ChartType = SeriesChartType.Column; // Hoặc Pie nếu thích

            foreach (var item in listNV)
            {
                // Bây giờ gõ item.TenNhanVien sẽ tự động gợi ý code và không bị lỗi nữa
                series.Points.AddXY(item.TenNhanVien, item.TongDoanhThu);
            }

            chartRevenue.Series.Add(series);
            chartRevenue.Titles.Add("Biểu Đồ Doanh Số Theo Nhân Viên");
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

