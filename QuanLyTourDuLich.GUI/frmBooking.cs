using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Web; // Cần cho HttpUtility (Add Reference System.Web)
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
        private const string BANK_ID = "970418"; // BIN của Vietcombank
        private const string ACCOUNT_NO = "1023456789"; // STK của bạn
        private const string ACCOUNT_NAME = "NGUYEN LE NGUYEN QUAN"; // Tên chủ TK
        // --------------------------------------------------------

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

            // *** SỬA LẠI: LƯU BOOKING NGAY ĐỂ LẤY ID THẬT ***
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

            _pendingBooking = createdBooking; // Cập nhật booking với ID thật
            ShowPaymentInfo(_pendingBooking);
        }

        private void ShowPaymentInfo(Bookings booking)
        {
            string paymentContent = $"BK{booking.BookingID} {GetLastName(_currentUser.Full_name ?? "")}";
            long amount = (long)booking.TotalPrice; // Dùng long

            lblBankInfo.Text = $@"Ngân hàng: {BANK_ID} (Vietcombank)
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
        }

        private string GetLastName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return string.Empty;
            var nameParts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return nameParts.Length > 0 ? nameParts[nameParts.Length - 1] : string.Empty;
        }

        // --- *** SỬA SỰ KIỆN NÀY: BỎ FORM CHỜ *** ---
        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            if (_pendingBooking == null) return;

            // Cập nhật số chỗ tour (chỉ trong biến tạm thời)
            _currentTour.AvailableSlots -= _pendingBooking.NumberOfPeople;

            MessageBox.Show("Yêu cầu đặt tour của bạn đã được ghi nhận.\nChúng tôi sẽ kiểm tra thanh toán và xác nhận booking sớm nhất qua trang cá nhân của bạn.",
                            "Chờ Xác Nhận", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // *** BỎ FORM CHỜ ***
            // using(frmWaitingForPayment waitingForm = new frmWaitingForPayment(_pendingBooking.BookingID))
            // { ... }

            this.DialogResult = DialogResult.OK; // Báo cho form Details biết là đã xong
            this.Close();
        }
    }
}