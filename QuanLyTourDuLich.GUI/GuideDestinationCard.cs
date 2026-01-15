using QuanLyTourDuLich.DAL.Models;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class GuideDestinationCard : UserControl
    {
        private Destinations _destination;

        // Event để thông báo khi card này được click
        public event EventHandler<Destinations> CardClicked;

        public GuideDestinationCard()
        {
            InitializeComponent();
            // Gắn sự kiện click cho tất cả các control bên trong để chúng hoạt động như một
            this.Click += OnCardClick;
            this.picDestination.Click += OnCardClick;
            this.lblDestinationName.Click += OnCardClick;
            this.panelMain.Click += OnCardClick;
        }

        public void SetData(Destinations destination)
        {
            _destination = destination;
            if (_destination == null) return;

            lblDestinationName.Text = _destination.Name;
            picDestination.Image = LoadImageFromFile(_destination.ImageUrl);
        }

        private void OnCardClick(object sender, EventArgs e)
        {
            // Kích hoạt event CardClicked khi bất kỳ phần nào của card được click
            CardClicked?.Invoke(this, _destination); // <<< Gửi kèm _destination
        }

        // Tải ảnh (Sửa lại đường dẫn)
        private Image LoadImageFromFile(string relativeImagePath)
        {
            if (string.IsNullOrWhiteSpace(relativeImagePath))
                return CreatePlaceholderImage("No image path", picDestination.Width, picDestination.Height);

            try
            {
                // Đường dẫn thư mục chạy file .exe (thường là bin/Debug)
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
                    // Trả về ảnh "placeholder" nếu file không tồn tại
                    return CreatePlaceholderImage($"Not Found:\n{Path.GetFileName(relativeImagePath)}", picDestination.Width, picDestination.Height);
                }
            }
            catch (Exception ex)
            {
                return CreatePlaceholderImage($"Error:\n{ex.Message}", picDestination.Width, picDestination.Height);
            }
        }

        private Image CreatePlaceholderImage(string message, int width, int height)
        {
            // Lấy kích thước từ control nếu nó đã được khởi tạo
            if (width <= 0) width = this.Width > 0 ? this.Width : 200;
            if (height <= 0) height = this.Height > 0 ? (this.Height - 50) : 150; // Trừ 50 cho tên

            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Gainsboro);
                using (Font font = new Font("Arial", 8))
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