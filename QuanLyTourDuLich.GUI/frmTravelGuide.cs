using Guna.UI2.WinForms;
using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmTravelGuide : Form
    {
        private DestinationBUS _destinationBUS;
        private List<Destinations> _allDestinations;
        public frmTravelGuide()
        {
            InitializeComponent();
            _destinationBUS = new DestinationBUS();
            // Kéo form bằng panel header
            guna2DragControl1.SetDrag(panelHeader);
        }

        private void frmTravelGuide_Load(object sender, EventArgs e)
        {
            LoadDestinationsSlider();
            panelDetailsContent.Visible = false; // <<< Sửa: Ẩn panel chứa nội dung
            lblPrompt.Visible = true; // Hiển thị lời nhắc
        }

        private void LoadDestinationsSlider()
        {
            try
            {
                _allDestinations = _destinationBUS.GetAllDestinations();
                if (_allDestinations == null || !_allDestinations.Any())
                {
                    lblPrompt.Text = "Không có cẩm nang nào để hiển thị.";
                    return;
                }

                panelSlider.Controls.Clear();
                panelSlider.SuspendLayout();

                foreach (var dest in _allDestinations)
                {
                    GuideDestinationCard card = new GuideDestinationCard();
                    card.SetData(dest);
                    card.CardClicked += Card_CardClicked; // Gắn sự kiện click
                    panelSlider.Controls.Add(card);
                }

                panelSlider.ResumeLayout(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải cẩm nang: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Khi một thẻ tỉnh được click
        private void Card_CardClicked(object sender, Destinations dest) // <<< Sửa lại (nhận Destinations)
        {
            if (dest != null)
            {
                ShowDestinationDetails(dest.DestinationID);
            }
        }

        // Hiển thị chi tiết
        private void ShowDestinationDetails(int destinationId)
        {
            try
            {
                // Gọi hàm mới từ BUS để lấy điểm đến VÀ các tour liên quan
                Destinations destDetails = _destinationBUS.GetDestinationWithTours(destinationId);

                if (destDetails == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin chi tiết.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Cuộn panel chi tiết lên đầu
                panelDetails.AutoScrollPosition = new Point(0, 0);

                // Hiển thị thông tin khái quát
                lblSelectedName.Text = destDetails.Name;
                lblSelectedDescription.Text = destDetails.Description;
                picSelectedImage.Image = LoadImageFromFile(destDetails.ImageUrl);

                // Hiển thị các tour/khu du lịch nổi bật
                flpTours.SuspendLayout();
                flpTours.Controls.Clear();

                if (destDetails.Tours != null && destDetails.Tours.Any())
                {
                    label3.Visible = true; // Hiện tiêu đề "Các tour"
                    foreach (var tour in destDetails.Tours)
                    {
                        // Chúng ta có thể dùng lại TourCardControl
                        TourCardControl tourCard = new TourCardControl();
                        tourCard.SetTourData(tour);
                        // Gắn sự kiện để mở frmTourDetails
                        tourCard.DetailsButtonClicked += TourCard_DetailsButtonClicked;
                        flpTours.Controls.Add(tourCard);
                    }
                }
                else
                {
                    label3.Visible = false; // Ẩn tiêu đề "Các tour"
                    Label lblNoTours = new Label
                    {
                        Text = "Chưa có tour nào nổi bật tại địa điểm này.",
                        Font = new Font("Segoe UI", 10F),
                        ForeColor = Color.Gray,
                        AutoSize = true,
                        Padding = new Padding(10)
                    };
                    flpTours.Controls.Add(lblNoTours);
                }

                flpTours.ResumeLayout(true);

                // Hiển thị panel chi tiết
                lblPrompt.Visible = false;
                panelDetailsContent.Visible = true; // <<< Sửa: Hiện panel chứa nội dung
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- *** HÀM MỚI: Xử lý khi click "Xem chi tiết" tour *** ---
        private void TourCard_DetailsButtonClicked(object sender, TourCardControl.TourEventArgs e)
        {
            // Tìm frmMain
            frmMain mainForm = Application.OpenForms.OfType<frmMain>().FirstOrDefault();
            if (mainForm != null)
            {
                // Gọi hàm public của frmMain để xử lý (vì frmMain có logic login)
                mainForm.HandleTourCardClick(e.Tour);
            }
        }

        // Nút Close
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Tải ảnh (Sửa lại đường dẫn)
        private Image LoadImageFromFile(string relativeImagePath)
        {
            if (string.IsNullOrWhiteSpace(relativeImagePath))
            {
                return CreatePlaceholderImage("No image path", picSelectedImage.Width, picSelectedImage.Height);

            }
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string normalizedPath = relativeImagePath.Replace("~/", "").Replace('/', Path.DirectorySeparatorChar);
                string fullPath = Path.Combine(basePath, normalizedPath);



                if (File.Exists(fullPath))
                {
                    using (var bmpTemp = new Bitmap(fullPath))
                    {
                        return new Bitmap(bmpTemp);
                    }
                }
                else
                {
                    return CreatePlaceholderImage($"Not Found:\n{normalizedPath}", picSelectedImage.Width, picSelectedImage.Height);
                }
            }
            catch (Exception ex)
            {
                return CreatePlaceholderImage($"Error:\n{ex.Message}", picSelectedImage.Width, picSelectedImage.Height);
            }
        }

        private Image CreatePlaceholderImage(string message, int width, int height)
        {
            if (width <= 0) width = 300;
            if (height <= 0) height = 200;
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Gainsboro);
                using (Font font = new Font("Arial", 9))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(message, font, Brushes.DarkRed, new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
                }
            }
            return bmp;
        }
    }
}