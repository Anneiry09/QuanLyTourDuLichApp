using QuanLyTourDuLich.DAL.Models;
using QuanLyTourDuLich.GUI; // Thêm using này để gọi frmBooking
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmTourDetails : Form
    {
        private Tours _currentTour;
        private User_tour _currentUser;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;

        public frmTourDetails(Tours tour, User_tour user)
        {
            InitializeComponent();
            _currentTour = tour;
            _currentUser = user;

            guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this);
            guna2ShadowForm1.ShadowColor = System.Drawing.Color.Black;
            guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.guna2Panel1);
        }

        private void frmTourDetails_Load(object sender, EventArgs e)
        {
            if (_currentTour == null)
            {
                MessageBox.Show("Không có thông tin tour để hiển thị.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            LoadTourData(); // Tải dữ liệu
        }

        private void LoadTourData()
        {
            lblTourName.Text = _currentTour.Name;
            lblPrice.Text = _currentTour.BasePrice.ToString("N0") + " đ / người";
            lblDestination.Text = "Điểm đến: " + (_currentTour.Destinations?.Name ?? "N/A");
            lblStartDate.Text = "Khởi hành: " + _currentTour.StartDate.ToString("dd/MM/yyyy");
            lblDuration.Text = $"Thời lượng: {_currentTour.DurationDays} ngày";
            lblDeparturePoint.Text = "Điểm khởi hành: " + _currentTour.DeparturePoint;
            lblAvailableSlots.Text = $"Số chỗ còn lại: {_currentTour.AvailableSlots}";
            lblDescription.Text = _currentTour.Description;
            picTourImage.Image = LoadImageFromFile(_currentTour.ImageUrl);

            if (_currentTour.AvailableSlots <= 0)
            {
                btnBookNow.Enabled = false;
                btnBookNow.Text = "HẾT CHỖ";
                btnBookNow.FillColor = Color.Gray;
            }
        }

        private Image LoadImageFromFile(string relativeImagePath)
        {
            if (string.IsNullOrWhiteSpace(relativeImagePath)) { return CreatePlaceholderImage("Không có ảnh"); }
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string fullPath = Path.Combine(basePath, relativeImagePath.Replace("~/", "").Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(fullPath)) { using (var bmpTemp = new Bitmap(fullPath)) { return new Bitmap(bmpTemp); } }
                else { return CreatePlaceholderImage($"Ảnh lỗi:\n{relativeImagePath}"); }
            }
            catch (Exception ex) { return CreatePlaceholderImage($"Lỗi tải ảnh:\n{ex.Message}"); }
        }

        private Image CreatePlaceholderImage(string message)
        {
            Bitmap bmp = new Bitmap(picTourImage.Width > 0 ? picTourImage.Width : 370, picTourImage.Height > 0 ? picTourImage.Height : 281);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Gainsboro);
                using (Font font = new Font("Arial", 9))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                { g.DrawString(message, font, Brushes.DarkRed, new RectangleF(0, 0, bmp.Width, bmp.Height), sf); }
            }
            return bmp;
        }

        // --- *** CẬP NHẬT SỰ KIỆN NÀY *** ---
        private void btnBookNow_Click(object sender, EventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.Abort; // Báo cho frmMain biết để logout
                this.Close();
                return;
            }
            if (_currentTour.AvailableSlots <= 0)
            {
                MessageBox.Show("Tour này đã hết chỗ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (frmBooking bookingForm = new frmBooking(_currentTour, _currentUser))
            {
                this.Hide();
                DialogResult bookingResult = bookingForm.ShowDialog();

                // Sau khi form booking đóng
                if (bookingResult == DialogResult.OK) // Nếu user đã qua bước thanh toán
                {
                    // Cập nhật lại số chỗ (vì booking đã được tạo với status PENDING)
                    var tourBUS_temp = new BUS.TourBUS();
                    var updatedTour = tourBUS_temp.GetTourById(_currentTour.TourID);
                    if (updatedTour != null) _currentTour = updatedTour;
                    tourBUS_temp.Dispose();

                    LoadTourData(); // Tải lại dữ liệu lên form

                    this.DialogResult = DialogResult.OK; // Báo cho frmMain biết để refresh
                    this.Close(); // Đóng form chi tiết
                }
                else // Nếu user hủy (từ form booking)
                {
                    this.Show(); // Hiện lại form chi tiết
                                 // Không cần làm gì thêm
                }
            }
        }
    }
}