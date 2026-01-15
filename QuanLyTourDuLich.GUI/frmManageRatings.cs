using QuanLyTourDuLich.BUS; // Nhớ using BUS
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmManageRatings : Form
    {
        private RatingBUS _ratingBUS;

        public frmManageRatings()
        {
            InitializeComponent();
            _ratingBUS = new RatingBUS();
            // Đảm bảo DataGridView không tự tạo cột
            dgvRatings.AutoGenerateColumns = false;
        }

        private void frmManageRatings_Load(object sender, EventArgs e)
        {
            LoadRatings();
        }

        private void LoadRatings()
        {
            try
            {
                // Gọi hàm từ BUS để lấy ViewModel
                List<RatingAdminViewModel> ratingList = _ratingBUS.GetAllRatingsForAdmin();

                // Gán danh sách này làm nguồn dữ liệu
                dgvRatings.DataSource = ratingList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách đánh giá: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Đảm bảo giải phóng DbContext khi form đóng
        private void frmManageRatings_FormClosed(object sender, FormClosedEventArgs e)
        {
            _ratingBUS.Dispose();
        }
    }
}