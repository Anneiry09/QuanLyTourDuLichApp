using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Web; 
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Net;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmBooking : Form
    {
        private Tours _currentTour;
        private User_tour _currentUser;
        private BookingBUS bookingBUS;
        private UserBUS userBUS;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;

        private Bookings _pendingBooking = null;

        // --- Thông tin ngân hàng của Admin (Bạn PHẢI thay đổi) ---
        private const string BANK_ID = "970422"; // BIN của MBBank
        private const string ACCOUNT_NO = "0359228018"; // STK của bạn
        private const string ACCOUNT_NAME = "NGUYEN DANG AN"; // Tên chủ TK
        // --------------------------------------------------------

        // --- BIẾN MỚI CHO TIMER ---
        private int remainingSeconds = 900; // 15 phút (15 * 60)
        private bool isPaymentConfirmedOrCancelled = false; // Flag để quản lý việc đóng form

        public frmBooking(Tours tour, User_tour user)
        {
            InitializeComponent();
            _currentTour = tour;
            _currentUser = user;
            bookingBUS = new BookingBUS();
            userBUS = new UserBUS();

            guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this);
            guna2ShadowForm1.ShadowColor = System.Drawing.Color.Black;
            guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.guna2Panel1);

            // Không khởi tạo Timer ở đây, nó đã được kéo thả trong Designer
        }

        private void frmBooking_Load(object sender, EventArgs e)
        {
            if (_currentTour == null || _currentUser == null)
            {
                MessageBox.Show("Thiếu thông tin Tour hoặc Người dùng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblTourName.Text = _currentTour.Name;
            lblPricePerPerson.Text = $"Giá mỗi vé: {_currentTour.BasePrice:N0} đ";

            txtFullName.Text = _currentUser.Full_name;
            txtEmail.Text = _currentUser.Email;
            txtPhone.Text = _currentUser.Phone?.ToString() ?? string.Empty;

            numPeople.Maximum = _currentTour.AvailableSlots > 0 ? _currentTour.AvailableSlots : 1;
            numPeople.Value = Math.Max(numPeople.Minimum, Math.Min(1, numPeople.Maximum));

            UpdateTotalPrice();
        }

        private void numPeople_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            if (_currentTour != null)
            {
                decimal numberOfPeople = numPeople.Value;
                decimal totalPrice = _currentTour.BasePrice * numberOfPeople;
                lblTotalPrice.Text = $"Tổng tiền: {totalPrice:N0} đ";
            }
        }

        private void btnProceedToPayment_Click(object sender, EventArgs e)
        {
            if (_currentTour == null || _currentUser == null) return;

            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phoneStr = txtPhone.Text.Trim();
            int numberOfPeople = (int)numPeople.Value;

            List<string> errors = new List<string>();
            if (string.IsNullOrEmpty(fullName)) errors.Add("Họ và tên không được để trống.");
            if (string.IsNullOrEmpty(email)) errors.Add("Email không được để trống.");
            if (!userBUS.IsValidEmail(email)) errors.Add("Định dạng email không hợp lệ.");
            if (string.IsNullOrEmpty(phoneStr)) errors.Add("Số điện thoại không được để trống.");
            if (!int.TryParse(phoneStr, out int phoneInt)) errors.Add("Số điện thoại phải là số.");

            if (numberOfPeople <= 0 || numberOfPeople > _currentTour.AvailableSlots)
            {
                errors.Add($"Số lượng người phải từ 1 đến {_currentTour.AvailableSlots}.");
                numPeople.Maximum = _currentTour.AvailableSlots > 0 ? _currentTour.AvailableSlots : 1;
                numPeople.Value = Math.Max(numPeople.Minimum, Math.Min(numPeople.Value, numPeople.Maximum));
            }

            if (errors.Count > 0)
            {
                MessageBox.Show("Vui lòng kiểm tra lại thông tin:\n- " + string.Join("\n- ", errors),
                                "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal totalPrice = _currentTour.BasePrice * numberOfPeople;
            _pendingBooking = new Bookings
            {
                ID_user = _currentUser.ID_user,
                TourID = _currentTour.TourID,
                NumberOfPeople = numberOfPeople,
                TotalPrice = totalPrice,
                BookingDate = DateTime.Now,
                Status = "PENDING_PAYMENT"
            };

            Bookings createdBooking = bookingBUS.CreateBooking(_pendingBooking);
            if (createdBooking == null)
            {
                MessageBox.Show("Không thể tạo booking. Có thể tour vừa hết chỗ. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var tourBUS_temp = new TourBUS();
                _currentTour = tourBUS_temp.GetTourById(_currentTour.TourID);
                tourBUS_temp.Dispose();
                if (_currentTour != null)
                {
                    numPeople.Maximum = _currentTour.AvailableSlots > 0 ? _currentTour.AvailableSlots : 1;
                }
                return;
            }

            _pendingBooking = createdBooking;
            ShowPaymentInfo(_pendingBooking);
        }

        private void ShowPaymentInfo(Bookings booking)
        {
            string paymentContent = $"BK{booking.BookingID} {GetLastName(_currentUser.Full_name ?? "")}";
            long amount = (long)booking.TotalPrice;

            lblBankInfo.Text = $@"Ngân hàng: {BANK_ID} (MBBank)
Số tài khoản: {ACCOUNT_NO}
Chủ tài khoản: {ACCOUNT_NAME}

Nội dung CK: {paymentContent}
Số tiền: {amount:N0} đ";

            string qrUrl = $"https://img.vietqr.io/image/{BANK_ID}-{ACCOUNT_NO}-compact2.png" +
                           $"?amount={amount}" +
                           $"&addInfo={HttpUtility.UrlEncode(paymentContent)}";

            try
            {
                picQrCode.LoadAsync(qrUrl);
            }
            catch (Exception ex)
            {
                picQrCode.Image = null;
                Console.WriteLine("Lỗi tải QR: " + ex.Message);
            }

            // Ẩn/Hiện Controls
            lblTourName.Visible = false;
            lblPricePerPerson.Visible = false;
            lblFullName.Visible = false;
            txtFullName.Visible = false;
            lblEmail.Visible = false;
            txtEmail.Visible = false;
            lblPhone.Visible = false;
            txtPhone.Visible = false;
            lblNumPeople.Visible = false;
            numPeople.Visible = false;
            lblTotalPrice.Visible = false;
            btnProceedToPayment.Visible = false;

            grpPaymentInfo.Visible = true;
            this.AcceptButton = btnConfirmPayment;

            // --- *** BẮT ĐẦU TIMER *** ---
            lblTimerCountdown.Text = "Thời gian còn lại: 15:00";
            paymentTimer.Start();
            // ---------------------------
        }

        private string GetLastName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return string.Empty;
            var nameParts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return nameParts.Length > 0 ? nameParts[nameParts.Length - 1] : string.Empty;
        }


        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            if (_pendingBooking == null) return;

            // --- *** DỪNG TIMER VÀ ĐẶT CỜ *** ---
            paymentTimer.Stop();
            isPaymentConfirmedOrCancelled = true;
            // ------------------------------------

            // Cập nhật số chỗ tour (chỉ trong biến tạm thời)
            _currentTour.AvailableSlots -= _pendingBooking.NumberOfPeople;

            MessageBox.Show("Yêu cầu đặt tour của bạn đã được ghi nhận.\nChúng tôi sẽ kiểm tra thanh toán và xác nhận booking sớm nhất qua trang cá nhân của bạn.",
                            "Chờ Xác Nhận", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // --- *** HÀM MỚI: XỬ LÝ TIMER TICK *** ---
        private void PaymentTimer_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;

            if (remainingSeconds <= 0)
            {
                paymentTimer.Stop();
                isPaymentConfirmedOrCancelled = true;

                MessageBox.Show("Đã hết thời gian thanh toán. Booking của bạn đã được tự động hủy.",
                                "Hết hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                CancelBooking(); // Gọi hàm hủy
                this.DialogResult = DialogResult.Cancel; // Báo cho form cha là đã hủy
                this.Close();
            }
            else
            {
                TimeSpan time = TimeSpan.FromSeconds(remainingSeconds);
                lblTimerCountdown.Text = $"Thời gian còn lại: {time.ToString(@"mm\:ss")}";
            }
        }

        private void frmBooking_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Chỉ can thiệp nếu: User tự đóng (nút X), và form QR đang hiện, VÀ chưa hết giờ/chưa xác nhận
            if (e.CloseReason == CloseReason.UserClosing && grpPaymentInfo.Visible && !isPaymentConfirmedOrCancelled)
            {
                var result = MessageBox.Show("Bạn chưa xác nhận thanh toán.\nNếu bạn đóng bây giờ, booking sẽ bị hủy.\n\nBạn có chắc chắn muốn thoát?",
                                             "Xác nhận hủy",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    paymentTimer.Stop();
                    CancelBooking(); // Hủy booking
                    this.DialogResult = DialogResult.Cancel;
                }
                else
                {
                    e.Cancel = true; // Ngăn không cho form đóng
                }
            }
            else
            {
                // Nếu không thuộc trường hợp trên (ví dụ timer hết giờ, hoặc đã bấm xác nhận)
                // thì phải dừng timer để tránh nó tick khi form đã đóng
                paymentTimer.Stop();
            }
        }

        // --- *** HÀM MỚI: HÀM HỖ TRỢ HỦY BOOKING *** ---
        private void CancelBooking()
        {
            try
            {
                if (_pendingBooking != null && _pendingBooking.Status == "PENDING_PAYMENT")
                {
                    // Gọi BUS để cập nhật status -> việc này sẽ tự động cộng lại số chỗ
                    bookingBUS.UpdateBookingStatus(_pendingBooking.BookingID, "CANCELLED");
                    _pendingBooking.Status = "CANCELLED"; // Cập nhật trạng thái local
                    isPaymentConfirmedOrCancelled = true; // Đặt cờ
                }
            }
            catch (Exception ex)
            {
                // Nếu có lỗi cũng không sao, admin sẽ dọn dẹp sau
                Console.WriteLine("Lỗi khi tự động hủy booking: " + ex.Message);
            }
        }
    }
}
