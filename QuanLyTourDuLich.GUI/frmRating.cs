using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.DAL.Models;
using QuanLyTourDuLich.GUI;
using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmRating : Form
    {
        private RatingBUS _ratingBUS;
        private Bookings _bookingToRate;



        public frmRating(Bookings booking)
        {
            InitializeComponent();
            _ratingBUS = new RatingBUS();
            _bookingToRate = booking;

            // Hiển thị tên tour
            lblTourName.Text = _bookingToRate.Tours?.Name ?? "Tour không xác định";
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int ratingScore = (int)ratingStar.Value;
            string comment = txtComment.Text.Trim();

            if (ratingScore == 0)
            {
                MessageBox.Show("Vui lòng chọn số sao đánh giá (từ 1 đến 5).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
         
            try
            {
                Ratings newRating = new Ratings
                {
                    BookingID = _bookingToRate.BookingID,
                    UserID = _bookingToRate.ID_user,
                    TourID = _bookingToRate.TourID,
                    RatingScore = ratingScore,
                    Comment = comment
                };

                if (_ratingBUS.AddRating(newRating))
                {
                    MessageBox.Show("Cảm ơn bạn đã gửi đánh giá!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi đánh giá: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void ratingStar_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}

