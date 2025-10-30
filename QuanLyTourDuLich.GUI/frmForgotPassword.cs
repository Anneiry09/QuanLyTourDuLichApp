using QuanLyTourDuLich.BUS;
using System;
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmForgotPassword : Form
    {
        private UserBUS userBUS;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;

        public frmForgotPassword()
        {
            InitializeComponent();
            userBUS = new UserBUS(); // Khởi tạo BUS

            // Kích hoạt đổ bóng
            guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this);
            guna2ShadowForm1.ShadowColor = System.Drawing.Color.Black;
        }

        private async void btnSendCode_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            // Validate email cơ bản
            if (string.IsNullOrWhiteSpace(email)) // || !userBUS.IsValidEmail(email)) // Bỏ comment nếu có hàm IsValidEmail
            {
                MessageBox.Show("Vui lòng nhập địa chỉ email hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSendCode.Enabled = false; // Vô hiệu hóa nút trong khi gửi
            btnSendCode.Text = "ĐANG GỬI...";

            try
            {
                string resetToken = null;
                // Gọi BUS để tạo token
                bool tokenGenerated = userBUS.InitiatePasswordReset(email, out resetToken);

                if (tokenGenerated && !string.IsNullOrEmpty(resetToken))
                {
                    // Nếu tạo token thành công, gửi email (dùng async/await để không block UI)
                    bool emailSent = await System.Threading.Tasks.Task.Run(() =>
                        userBUS.SendResetEmail(email, resetToken) // Truyền token vào hàm gửi mail
                    );

                    if (emailSent)
                    {
                        MessageBox.Show("Đã gửi mã khôi phục đến email của bạn (nếu tài khoản tồn tại). Vui lòng kiểm tra hộp thư đến (và thư mục spam).",
                                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Mở form ResetPassword và truyền token qua (hoặc để user tự nhập)
                        using (frmResetPassword resetForm = new frmResetPassword()) // Truyền token qua constructor
                        {
                            this.Hide(); // Ẩn form này đi
                            resetForm.ShowDialog();
                        }
                        this.Close(); // Đóng form này sau khi form reset đóng
                    }
                    else
                    {
                        MessageBox.Show("Không thể gửi email khôi phục. Vui lòng kiểm tra lại cấu hình email trong App.config hoặc thử lại sau.",
                                        "Lỗi gửi email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Dù email không tồn tại, vẫn nên hiển thị thông báo chung để tránh lộ thông tin
                    MessageBox.Show("Nếu email bạn nhập khớp với một tài khoản, một mã khôi phục đã được gửi. Vui lòng kiểm tra hộp thư đến.",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Đóng form
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Luôn bật lại nút và khôi phục text sau khi xử lý xong
                if (btnSendCode.IsHandleCreated) // Kiểm tra control còn tồn tại không
                {
                    btnSendCode.Enabled = true;
                    btnSendCode.Text = "GỬI MÃ KHÔI PHỤC";
                }
            }
        }
    }
}