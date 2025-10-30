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
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;

        // Constructor nhận User_tour từ frmMain
        public frmProfile(User_tour user)
        {
            InitializeComponent();
            userBUS = new UserBUS();
            bookingBUS = new BookingBUS(); // *** KHỞI TẠO BOOKING BUS ***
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
        private void LoadBookingHistory()
        {
            if (_currentUser == null) return;

            try
            {
                // Gọi BUS để lấy danh sách booking của user hiện tại
                List<Bookings> bookings = bookingBUS.GetBookingsByUserId(_currentUser.ID_user);

                if (bookings != null && bookings.Any())
                {
                    // Tạo danh sách mới chỉ chứa các cột cần hiển thị (dùng anonymous type)
                    var displayList = bookings.Select(b => new {
                        TourName = b.Tours?.Name ?? "N/A", // Lấy tên tour (nếu Tours không null)
                        BookingDate = b.BookingDate,
                        NumberOfPeople = b.NumberOfPeople,
                        TotalPrice = b.TotalPrice,
                        Status = b.Status
                    }).ToList();

                    // Gán vào DataGridView
                    dgvBookingHistory.DataSource = displayList;

                    // Tính tổng chi tiêu
                    decimal totalSpending = bookings.Sum(b => b.TotalPrice);
                    lblTotalSpendingValue.Text = totalSpending.ToString("N0") + " đ"; // Format tiền tệ
                }
                else
                {
                    // Nếu không có booking nào
                    dgvBookingHistory.DataSource = null; // Xóa dữ liệu cũ (nếu có)
                    lblTotalSpendingValue.Text = "0 đ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử đặt tour:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvBookingHistory.DataSource = null;
                lblTotalSpendingValue.Text = "Lỗi";
            }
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

        // Xử lý nút "Đóng" (Giữ nguyên)
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}