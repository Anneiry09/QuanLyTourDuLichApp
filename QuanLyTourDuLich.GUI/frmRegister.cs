using QuanLyTourDuLich.BUS; // Đảm bảo bạn có namespace BUS
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmRegister : Form
    {
        private UserBUS userBUS;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;

        public frmRegister()
        {
            InitializeComponent();
            userBUS = new UserBUS(); // Khởi tạo BUS

            // Kích hoạt hiệu ứng đổ bóng
            guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this);
            guna2ShadowForm1.ShadowColor = System.Drawing.Color.Black;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // 1. Thu thập dữ liệu
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim(); // Lấy dạng string để truyền vào BUS

            // 2. Validate dữ liệu cơ bản
            List<string> errors = new List<string>();
            if (string.IsNullOrEmpty(username)) errors.Add("Tên đăng nhập không được để trống.");
            if (string.IsNullOrEmpty(password)) errors.Add("Mật khẩu không được để trống.");
            if (password.Length < 6) errors.Add("Mật khẩu phải có ít nhất 6 ký tự.");
            if (password != confirmPassword) errors.Add("Xác nhận mật khẩu không khớp.");
            if (string.IsNullOrEmpty(fullName)) errors.Add("Họ và tên không được để trống.");
            if (string.IsNullOrEmpty(email)) errors.Add("Email không được để trống.");
            // Có thể thêm validate định dạng email ở đây nếu muốn
            // if (!userBUS.IsValidEmail(email)) errors.Add("Định dạng email không hợp lệ."); // Nếu bạn có hàm IsValidEmail trong BUS

            // Validate phone là số (chỉ kiểm tra nếu người dùng nhập)
            if (!string.IsNullOrEmpty(phone) && !int.TryParse(phone, out _))
            {
                errors.Add("Số điện thoại phải là dạng số.");
            }


            if (errors.Count > 0)
            {
                MessageBox.Show("Vui lòng kiểm tra lại thông tin:\n- " + string.Join("\n- ", errors),
                                "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Gọi BUS để đăng ký (dùng hàm Register từ UserBUS.cs bạn cung cấp)
            try
            {
                // Truyền các tham số theo đúng thứ tự của hàm Register trong UserBUS.cs
                bool registerSuccess = userBUS.Register(fullName, username, email, phone, password, confirmPassword);

                if (registerSuccess)
                {
                    MessageBox.Show("Đăng ký tài khoản thành công! Vui lòng đăng nhập.",
                                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Đóng form đăng ký để quay lại form Login
                }
                else
                {
                    // Lỗi này có thể do username/email đã tồn tại hoặc lỗi khác từ BUS
                    MessageBox.Show("Đăng ký thất bại. Tên đăng nhập hoặc email có thể đã tồn tại.",
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Bắt các lỗi không mong muốn khác
                MessageBox.Show("Đã xảy ra lỗi trong quá trình đăng ký:\n" + ex.Message,
                                "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void llblLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Chỉ cần đóng form này là sẽ quay lại form Login đã bị ẩn đi trước đó
            this.Close();
        }
    }
}