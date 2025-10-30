using QuanLyTourDuLich.BUS;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmResetPassword : Form
    {
        private UserBUS userBUS;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;
        private string _resetToken; // Biến để lưu token

        // Constructor nhận token từ form trước
        public frmResetPassword(string token)
        {
            InitializeComponent();
            userBUS = new UserBUS(); // Khởi tạo BUS

            _resetToken = token; // Lưu token lại
            txtToken.Text = token; // Hiển thị token (có thể ẩn đi nếu muốn)
            txtToken.ReadOnly = true; // Không cho sửa token

            // Kích hoạt đổ bóng
            guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this);
            guna2ShadowForm1.ShadowColor = System.Drawing.Color.Black;
        }

        // Constructor mặc định (nếu không truyền token)
        public frmResetPassword() : this(string.Empty) // Gọi constructor kia với token rỗng
        {
            txtToken.ReadOnly = false; // Cho phép nhập token nếu không được truyền vào
            txtToken.PlaceholderText = "Nhập mã khôi phục từ email";
        }


        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu
            string token = txtToken.Text.Trim(); // Lấy token từ textbox
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // 2. Validate
            List<string> errors = new List<string>();
            if (string.IsNullOrWhiteSpace(token)) errors.Add("Mã khôi phục không được để trống.");
            if (string.IsNullOrWhiteSpace(newPassword)) errors.Add("Mật khẩu mới không được để trống.");
            if (newPassword.Length < 6) errors.Add("Mật khẩu mới phải có ít nhất 6 ký tự.");
            if (newPassword != confirmPassword) errors.Add("Xác nhận mật khẩu mới không khớp.");

            if (errors.Count > 0)
            {
                MessageBox.Show("Vui lòng kiểm tra lại thông tin:\n- " + string.Join("\n- ", errors),
                                "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Gọi BUS để reset mật khẩu
            try
            {
                // Dùng hàm ResetPasswordByToken từ UserBUS.cs của bạn
                bool resetSuccess = userBUS.ResetPasswordByToken(token, newPassword, confirmPassword);

                if (resetSuccess)
                {
                    MessageBox.Show("Đặt lại mật khẩu thành công! Vui lòng đăng nhập bằng mật khẩu mới.",
                                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Đóng form này
                }
                else
                {
                    MessageBox.Show("Mã khôi phục không hợp lệ hoặc đã hết hạn. Vui lòng thử lại.",
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi trong quá trình đặt lại mật khẩu:\n" + ex.Message,
                                "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}