using QuanLyTourDuLich.DAL.Models; // Namespace Models
using System;
using System.Drawing; // Cần cho Image
using System.IO; // Cần cho Path
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class TourCardControl : UserControl
    {
        private Tours currentTour; // Lưu trữ thông tin tour

        // Event để thông báo khi nút "Xem chi tiết" được bấm
        // Sửa đổi EventArgs để gửi cả đối tượng Tour
        public event EventHandler<TourEventArgs> DetailsButtonClicked;

        public TourCardControl()
        {
            InitializeComponent();
        }

        // Phương thức để nạp dữ liệu tour vào control
        public void SetTourData(Tours tour)
        {
            currentTour = tour;
            if (tour == null) return;

            lblTourName.Text = tour.Name;
            lblPrice.Text = tour.BasePrice.ToString("N0") + " đ";
            lblDestination.Text = "Điểm đến: " + (tour.Destinations?.Name ?? "N/A");
            lblStartDate.Text = "Khởi hành: " + tour.StartDate.ToString("dd/MM/yyyy");

            // Gọi hàm load ảnh mới
            LoadTourImage(tour.ImageUrl);
        }

        /// <summary>
        /// Tải ảnh từ file một cách an toàn, dựa trên đường dẫn tương đối từ DB.
        /// </summary>
        private Image LoadImageFromFile(string relativeImagePath)
        {
            // Mặc định trả về null nếu không có đường dẫn
            if (string.IsNullOrWhiteSpace(relativeImagePath))
            {
                // Hoặc trả về ảnh placeholder nếu bạn có
                return CreatePlaceholderImage("No image path");
            }

            try
            {
                // Lấy đường dẫn thư mục chạy ứng dụng (thường là bin/Debug)
                string basePath = AppDomain.CurrentDomain.BaseDirectory;

                // Chuẩn hóa đường dẫn tương đối từ DB (loại bỏ ~, đổi / thành \)
                string normalizedPath = relativeImagePath.Replace("~/", "").Replace('/', Path.DirectorySeparatorChar);

                // Kết hợp đường dẫn (đi lên 2 cấp từ bin/Debug để đến thư mục project, rồi vào thư mục Images)
                // string fullPath = Path.Combine(basePath, "..\\..\\", normalizedPath); // Cách này có thể không ổn định khi deploy

                // *** CÁCH TỐT HƠN: Giả định thư mục Images được copy vào thư mục Output ***
                // (Nhờ cài đặt "Copy to Output Directory = Copy if newer")
                string fullPath = Path.Combine(basePath, normalizedPath);


                if (File.Exists(fullPath))
                {
                    // Dùng cách này để đọc file mà không khóa nó
                    using (var bmpTemp = new Bitmap(fullPath))
                    {
                        return new Bitmap(bmpTemp);
                    }
                }
                else
                {
                    Console.WriteLine($"Ảnh không tồn tại: {fullPath}"); // Ghi log để debug
                    // Trả về ảnh "placeholder" nếu file không tồn tại
                    return CreatePlaceholderImage($"Not Found:\n{normalizedPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi load ảnh '{relativeImagePath}': {ex.Message}");
                // Trả về ảnh báo lỗi chung
                return CreatePlaceholderImage($"Error:\n{ex.Message}");
            }
        }

        /// <summary>
        /// Tạo ảnh placeholder với text thông báo.
        /// </summary>
        private Image CreatePlaceholderImage(string message)
        {
            Bitmap bmp = new Bitmap(picTourImage.Width > 0 ? picTourImage.Width : 200,
                                    picTourImage.Height > 0 ? picTourImage.Height : 140); // Lấy kích thước từ PictureBox
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Gainsboro); // Nền xám nhạt
                using (Font font = new Font("Arial", 8))
                {
                    using (StringFormat sf = new StringFormat())
                    {
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;
                        g.DrawString(message, font, Brushes.DarkRed, new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
                    }
                }
            }
            return bmp;
        }


        /// <summary>
        /// Hàm gọi LoadImageFromFile và gán vào PictureBox
        /// </summary>
        private void LoadTourImage(string imageUrl)
        {
            picTourImage.Image = LoadImageFromFile(imageUrl);
        }


        // Khi nút Xem chi tiết được bấm, kích hoạt Event
        private void btnDetails_Click(object sender, EventArgs e)
        {
            // Kích hoạt event và gửi kèm cả đối tượng Tour
            DetailsButtonClicked?.Invoke(this, new TourEventArgs(currentTour));
        }

        // Lớp EventArgs tùy chỉnh để gửi kèm đối tượng Tour
        public class TourEventArgs : EventArgs
        {
            public Tours Tour { get; private set; }
            public TourEventArgs(Tours tour) { Tour = tour; }
        }
    }
}