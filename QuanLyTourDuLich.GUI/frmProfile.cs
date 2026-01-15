using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq; // Cần cho LINQ (Select, Sum)
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmProfile : Form
    {
        private UserBUS userBUS;
        private BookingBUS bookingBUS; // *** THÊM BOOKING BUS ***
        private User_tour _currentUser; // Biến lưu thông tin user đang đăng nhập
        private RatingBUS ratingBUS; // <<< THÊM RATING BUS
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;


        // --- *** THÊM LỚP VIEWMODEL MỚI *** ---
        public class BookingHistoryViewModel
        {
            // Các thuộc tính để hiển thị trên Grid
            public string TourName { get; set; }
            public DateTime BookingDate { get; set; }
            public int NumberOfPeople { get; set; }
            public decimal TotalPrice { get; set; }
            public string Status { get; set; }
            public string RatingStatus { get; set; }
            public bool IsRated { get; set; }
            public DateTime TourStartDate { get; set; }
            public int TourDurationDays { get; set; }

            // Thuộc tính ẩn để xử lý logic
            public Bookings OriginalBooking { get; set; } // <<< Lưu booking gốc
        }
        // Constructor nhận User_tour từ frmMain

        public frmProfile(User_tour user)
        {
            InitializeComponent();

            dgvBookingHistory.SelectionChanged += dgvBookingHistory_SelectionChanged;

            userBUS = new UserBUS();
            bookingBUS = new BookingBUS(); // *** KHỞI TẠO BOOKING BUS ***
            ratingBUS = new RatingBUS(); // <<< KHỞI TẠO RATING BUS
            _currentUser = user; // Lưu lại thông tin user

            // Kích hoạt đổ bóng
            guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this);
            guna2ShadowForm1.ShadowColor = System.Drawing.Color.Black;

            // *** CẤU HÌNH DATAGRIDVIEW BAN ĐẦU ***
            dgvBookingHistory.AutoGenerateColumns = false; // Tắt tự tạo cột
        }

        // Load dữ liệu user lên form khi form mở
        private void frmProfile_Load(object sender, EventArgs e)
        {
            if (_currentUser != null)
            {
                txtUsername.Text = _currentUser.Username;
                txtFullName.Text = _currentUser.Full_name;
                txtEmail.Text = _currentUser.Email;
                txtPhone.Text = _currentUser.Phone?.ToString() ?? string.Empty;

                // *** GỌI HÀM TẢI LỊCH SỬ BOOKING ***
                LoadBookingHistory();
            }
            else
            {
                MessageBox.Show("Không thể tải thông tin người dùng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close(); // Đóng form nếu không có thông tin user
            }
        }

        // --- *** HÀM MỚI ĐỂ TẢI LỊCH SỬ BOOKING *** ---
        // --- *** SỬA LẠI HÀM NÀY ĐỂ DÙNG VIEWMODEL *** ---
        private void LoadBookingHistory()
        {
            if (_currentUser == null) return;

            try
            {
                // Lấy danh sách booking (đã include Tours)
                List<Bookings> bookings = bookingBUS.GetBookingsByUserId(_currentUser.ID_user);

                if (bookings != null && bookings.Any())
                {
                    // Chuyển đổi sang ViewModel
                    var displayList = bookings.Select(b => {
                        // Tính toán logic
                        DateTime tourEndDate = b.Tours?.StartDate.AddDays(b.Tours?.DurationDays ?? 0) ?? DateTime.MinValue;
                        bool isCompleted = (b.Status == "CONFIRMED" && tourEndDate < DateTime.Now);
                        string ratingStatusText = "";

                        if (isCompleted)
                        {
                            ratingStatusText = b.IsRated ? "Đã đánh giá" : "Chưa đánh giá";
                        }
                        else
                        {
                            ratingStatusText = (b.Status == "CANCELLED") ? "Đã hủy" : "Chưa hoàn thành";
                        }

                        // Trả về ViewModel
                        return new BookingHistoryViewModel
                        {
                            TourName = b.Tours?.Name ?? "N/A",
                            BookingDate = b.BookingDate,
                            NumberOfPeople = b.NumberOfPeople,
                            TotalPrice = b.TotalPrice,
                            Status = b.Status,
                            RatingStatus = ratingStatusText, // <<< GÁN GIÁ TRỊ MỚI
                            IsRated = b.IsRated,
                            TourStartDate = b.Tours?.StartDate ?? DateTime.MinValue,
                            TourDurationDays = b.Tours?.DurationDays ?? 0,
                            OriginalBooking = b
                        };
                    }).ToList();

                    dgvBookingHistory.DataSource = displayList;



                    // Tính tổng chi tiêu (chỉ tính các tour đã xác nhận)
                    decimal totalSpending = bookings
                                            .Where(b => b.Status == "CONFIRMED")
                                            .Sum(b => b.TotalPrice);
                    lblTotalSpendingValue.Text = totalSpending.ToString("N0") + " đ";
                }
                else
                {
                    dgvBookingHistory.DataSource = null;
                    lblTotalSpendingValue.Text = "0 đ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử đặt tour:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvBookingHistory.DataSource = null;
                lblTotalSpendingValue.Text = "Lỗi";
            }
            // Tắt nút đánh giá khi load xong
            btnRateSelectedTour.Enabled = false;
        }

    
        // Xử lý nút "Cập nhật thông tin" (Giữ nguyên)
        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            string newFullName = txtFullName.Text.Trim();
            string newEmail = txtEmail.Text.Trim();
            string newPhone = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(newFullName))
            {
                MessageBox.Show("Họ và tên không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(newEmail))// || !userBUS.IsValidEmail(newEmail)) 
            {
                MessageBox.Show("Email không hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!string.IsNullOrEmpty(newPhone) && !int.TryParse(newPhone, out _))
            {
                MessageBox.Show("Số điện thoại phải là dạng số.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool updateSuccess = userBUS.UpdateProfile(_currentUser.ID_user, newFullName, newEmail, newPhone);

                if (updateSuccess)
                {
                    MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _currentUser.Full_name = newFullName;
                    _currentUser.Email = newEmail;
                    _currentUser.Phone = int.TryParse(newPhone, out int p) ? (int?)p : null;
                    // Cần thông báo cho frmMain cập nhật tên nếu nó thay đổi
                    this.DialogResult = DialogResult.OK; // Đặt DialogResult để frmMain biết có thay đổi
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cập nhật thất bại:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý nút "Đổi mật khẩu" (Giữ nguyên)
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string oldPassword = txtOldPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            List<string> errors = new List<string>();
            if (string.IsNullOrWhiteSpace(oldPassword)) errors.Add("Mật khẩu cũ không được để trống.");
            if (string.IsNullOrWhiteSpace(newPassword)) errors.Add("Mật khẩu mới không được để trống.");
            if (newPassword.Length < 6) errors.Add("Mật khẩu mới phải có ít nhất 6 ký tự.");
            if (newPassword != confirmPassword) errors.Add("Xác nhận mật khẩu mới không khớp.");

            if (errors.Count > 0)
            {
                MessageBox.Show("Vui lòng kiểm tra lại thông tin:\n- " + string.Join("\n- ", errors),
                                "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool changeSuccess = userBUS.ChangePassword(_currentUser.ID_user, oldPassword, newPassword, confirmPassword);

                if (changeSuccess)
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtOldPassword.Clear();
                    txtNewPassword.Clear();
                    txtConfirmPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đổi mật khẩu thất bại:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtOldPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();
            }
        }

        // Hàm này chạy mỗi khi user click vào một dòng
        private void dgvBookingHistory_SelectionChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem có hàng nào đang được chọn không
            if (dgvBookingHistory.CurrentRow != null)
            {
                var vm = dgvBookingHistory.CurrentRow.DataBoundItem as BookingHistoryViewModel;
                if (vm == null)
                {
                    btnRateSelectedTour.Enabled = false;
                    return;
                }

                // Tính toán lại logic (để chắc chắn)
                DateTime tourEndDate = vm.TourStartDate.AddDays(vm.TourDurationDays);
                bool canRate = (vm.Status == "CONFIRMED" && tourEndDate < DateTime.Now && !vm.IsRated);

                // Bật/Tắt nút
                btnRateSelectedTour.Enabled = canRate;
            }
            else
            {
                btnRateSelectedTour.Enabled = false;
            }
        }

        // Hàm này chạy khi user bấm nút "Đánh giá tour đã chọn"
        private void btnRateSelectedTour_Click(object sender, EventArgs e)
        {
            if (dgvBookingHistory.CurrentRow == null) return;

            var vm = dgvBookingHistory.CurrentRow.DataBoundItem as BookingHistoryViewModel;
            if (vm == null) return;

            // Kiểm tra lại lần nữa
            DateTime tourEndDate = vm.TourStartDate.AddDays(vm.TourDurationDays);
            bool canRate = (vm.Status == "CONFIRMED" && tourEndDate < DateTime.Now && !vm.IsRated);

            if (canRate)
            {
                using (frmRating ratingForm = new frmRating(vm.OriginalBooking))
                {
                    if (ratingForm.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadBookingHistory(); // Tải lại để cập nhật "Đã đánh giá"
                    }
                }
            }
        }

        // Xử lý nút "Đóng" (Giữ nguyên)
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}