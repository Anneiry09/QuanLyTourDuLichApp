using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.DAL.Models;
using System;
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmLogin : Form
    {
        private UserBUS userBUS;
        // Thêm Guna2ShadowForm để tạo hiệu ứng đổ bóng đẹp
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;

        public frmLogin()
        {
            InitializeComponent();
            userBUS = new UserBUS();

            // Kích hoạt hiệu ứng đổ bóng cho Form
            guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this);
            guna2ShadowForm1.ShadowColor = System.Drawing.Color.Black; // Or any other Color you prefer
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Reset trạng thái trước
            LoginSession.LoggedInUser = null;
            this.DialogResult = DialogResult.None;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập/email và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // *** SỬ DỤNG LOGIC LOGIN TỪ FILE UserBUS.cs CỦA BẠN ***
                User_tour loggedInUser = userBUS.Login(username, password);

                if (loggedInUser != null)
                {
                    LoginSession.LoggedInUser = loggedInUser;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập/email hoặc mật khẩu không đúng.", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi trong quá trình đăng nhập:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ClearPassword()
        {
            txtPassword.Clear();
            txtUsername.Focus();
        }

        // --- *** CẬP NHẬT SỰ KIỆN QUÊN MẬT KHẨU *** ---
        private void llblForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Ẩn form login
            this.Hide();
            // Mở form quên mật khẩu
            using (frmForgotPassword forgotForm = new frmForgotPassword())
            {
                forgotForm.ShowDialog();
            }
            // Hiện lại form login sau khi form quên mật khẩu đóng
            this.Show();
            this.ClearPassword();
        }

        // Sự kiện cho link Đăng ký (Giữ nguyên)
        private void llblRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Ẩn form login đi
            this.Hide();

            // Mở form đăng ký
            using (frmRegister registerForm = new frmRegister())
            {
                registerForm.ShowDialog();
            }

            // Sau khi form đăng ký đóng (dù thành công hay không), hiện lại form login
            this.Show();
            this.ClearPassword(); // Xóa mật khẩu cũ đi
        }

        // Thoát ứng dụng nếu form này bị đóng trước khi login thành công (Giữ nguyên)
        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.DialogResult != DialogResult.OK) // Chỉ thoát nếu không phải do login thành công
            {
                Application.Exit();
            }
        }

        // Thêm nút đóng (X) trên GunaControlBox (Giữ nguyên)
        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
    //public static class LoginSession
    //{
    //    public static User_tour LoggedInUser { get; set; } = null;
    //}
}