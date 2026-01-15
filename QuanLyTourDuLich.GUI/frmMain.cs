using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Timers;
using System.Globalization;
using System.Text;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmMain : Form
    {
        private User_tour currentUser = null;
        private TourBUS tourBUS;
        private DestinationBUS destinationBUS; // *** THÊM DESTINATION BUS ***
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl_TopMost;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl_Header;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl_Search;

        public frmMain()
        {
            InitializeComponent();
            tourBUS = new TourBUS();
            destinationBUS = new DestinationBUS(); // *** KHỞI TẠO ***

            // Kích hoạt kéo thả cho 3 panel trên cùng
            guna2DragControl_TopMost = new Guna.UI2.WinForms.Guna2DragControl(this.panelTopMost);
            guna2DragControl_Header = new Guna.UI2.WinForms.Guna2DragControl(this.panelHeader);
            guna2DragControl_Search = new Guna.UI2.WinForms.Guna2DragControl(this.panelSearch);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            UpdateUIBasedOnLoginState();
            LoadFeaturedTours(); // Sửa lại: Gọi hàm gốc
            SetupImageSlider();
            LoadFilterOptions();
        }

        // --- TẢI CÁC TÙY CHỌN CHO BỘ LỌC NÂNG CAO ---
        private void LoadFilterOptions()
        {
            try
            {
                var destinations = destinationBUS.GetAllDestinations();
                destinations.Insert(0, new Destinations { DestinationID = 0, Name = "-- Tất cả điểm đến --" });

                cmbFilterDestination.DataSource = destinations;
                cmbFilterDestination.DisplayMember = "Name";
                cmbFilterDestination.ValueMember = "DestinationID";
                cmbFilterDestination.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách điểm đến cho bộ lọc: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void RefreshTours()
        {
            // Tải lại tất cả tour (không lọc)
            if (flpFeaturedTours.InvokeRequired)
            {
                flpFeaturedTours.Invoke(new MethodInvoker(LoadFeaturedTours));
            }
            else
            {
                LoadFeaturedTours();
            }
        }

        private void UpdateUIBasedOnLoginState()
        {
            if (currentUser != null)
            {
                panelSidebar.Visible = currentUser.IsAdmin;
                btnAccount.Text = GetLastName(currentUser.Full_name);
                toolStripStatusLabelUser.Text = $"User: {currentUser.Username} | Role: {(currentUser.IsAdmin ? "Admin" : "User")}";
            }
            else
            {
                btnAccount.Text = "Đăng nhập";
                panelSidebar.Visible = false;
                toolStripStatusLabelUser.Text = "User: Chưa đăng nhập";
            }
        }

        private string GetLastName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "Tài khoản";
            var nameParts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return nameParts.Length > 0 ? nameParts[nameParts.Length - 1] : "Tài khoản";
        }


        // --- HÀM GỐC: TẢI TẤT CẢ TOUR (KHÔNG LỌC) ---
        private void LoadFeaturedTours()
        {
            try
            {
                // (lọc tour cũ và tour ẩn) ***
                List<Tours> allTours = tourBUS.GetAvailableCustomerTours();
                LoadFeaturedTours(allTours); // Gọi hàm overload
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tour: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- HÀM (OVERLOAD): TẢI DANH SÁCH TOUR CỤ THỂ (ĐÃ LỌC) ---
        private void LoadFeaturedTours(List<Tours> toursToLoad)
        {
            flpFeaturedTours.SuspendLayout();
            flpFeaturedTours.Controls.Clear();
            try
            {
                if (toursToLoad != null && toursToLoad.Count > 0)
                {
                    foreach (var tour in toursToLoad)
                    {
                        TourCardControl tourCard = new TourCardControl();
                        tourCard.SetTourData(tour);
                        tourCard.DetailsButtonClicked += TourCard_DetailsButtonClicked;
                        tourCard.Margin = new Padding(10);
                        flpFeaturedTours.Controls.Add(tourCard);
                    }
                }
                else
                {
                    Label lblNoTours = new Label
                    {
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Text = "Không tìm thấy tour nào phù hợp với tiêu chí.",
                        Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                        ForeColor = Color.Gray,
                        Padding = new Padding(0, 50, 0, 0)
                    };
                    flpFeaturedTours.Controls.Add(lblNoTours);
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi hiển thị danh sách tour: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { flpFeaturedTours.ResumeLayout(true); }
        }


        // --- *** HÀM PUBLIC MỚI (ĐỂ frmTravelGuide GỌI) *** ---
        public void HandleTourCardClick(Tours selectedTour)
        {
            if (currentUser == null)
            {
                MessageBox.Show("Vui lòng đăng nhập để xem chi tiết tour.", "Yêu cầu đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PromptLogin();
            }
            else
            {
                // Kiểm tra xem form chi tiết đã mở chưa
                var existingForm = Application.OpenForms.OfType<frmTourDetails>().FirstOrDefault(f => f.Tag?.ToString() == selectedTour.TourID.ToString());
                if (existingForm != null)
                {
                    existingForm.BringToFront();
                    return;
                }

                // Mở form mới
                using (frmTourDetails detailsForm = new frmTourDetails(selectedTour, currentUser))
                {
                    detailsForm.Tag = selectedTour.TourID; // Đánh dấu form này
                    DialogResult result = detailsForm.ShowDialog(this);
                    if (result == DialogResult.OK || result == DialogResult.Abort)
                    {
                        RefreshTours(); // Tải lại tour (có thể hết chỗ)
                    }
                    if (result == DialogResult.Abort) // Bị logout do lỗi session
                    {
                        PerformLogout(false); // Đăng xuất không cần hỏi
                        PromptLogin();
                    }
                }
            }
        }

        // --- HÀM GỐC XỬ LÝ SỰ KIỆN CLICK (Bây giờ nó gọi hàm mới) ---
        private void TourCard_DetailsButtonClicked(object sender, TourCardControl.TourEventArgs e)
        {
            if (sender is TourCardControl card && e.Tour != null)
            {
                HandleTourCardClick(e.Tour); // Gọi hàm xử lý chung
            }
        }

        // --- SỰ KIỆN NÚT TÌM KIẾM (ĐÃ CẬP NHẬT) ---
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // 1. Tạo đối tượng tiêu chí
            TourSearchCriteria criteria = new TourSearchCriteria();

            // 2. Lấy từ khóa cơ bản
            criteria.Keyword = txtSearchDestination.Text.Trim();

            // 3. Lấy dữ liệu từ panel nâng cao (nếu nó đang hiển thị)
            if (panelAdvancedSearch.Visible)
            {
                // Lấy Destination ID
                if (cmbFilterDestination.SelectedValue != null && cmbFilterDestination.SelectedValue is int destId)
                {
                    criteria.DestinationID = destId;
                }

                // Lấy Giá tối thiểu
                if (!string.IsNullOrWhiteSpace(txtFilterMinPrice.Text))
                {
                    if (decimal.TryParse(txtFilterMinPrice.Text, out decimal minPrice))
                        criteria.MinPrice = minPrice;
                    else
                        txtFilterMinPrice.Text = ""; // Xóa nếu nhập sai
                }

                // Lấy Giá tối đa
                if (!string.IsNullOrWhiteSpace(txtFilterMaxPrice.Text))
                {
                    if (decimal.TryParse(txtFilterMaxPrice.Text, out decimal maxPrice))
                        criteria.MaxPrice = maxPrice;
                    else
                        txtFilterMaxPrice.Text = ""; // Xóa nếu nhập sai
                }

                // Lấy Số chỗ
                if (numFilterMinSlots.Value > 0)
                {
                    criteria.MinSlots = (int)numFilterMinSlots.Value;
                }
            }

            // 4. Gọi hàm BUS đã nâng cấp
            try
            {
                // *** SỬA LẠI: Gọi hàm Search mới của Khách hàng ***
                List<Tours> searchResults = tourBUS.SearchAvailableCustomerTours(criteria);
                LoadFeaturedTours(searchResults); // Tải kết quả lên FlowLayoutPanel
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tìm kiếm tour: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // --- HÀM MỚI: XÓA CÁC BỘ LỌC NÂNG CAO ---
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            cmbFilterDestination.SelectedIndex = 0;
            txtFilterMinPrice.Clear();
            txtFilterMaxPrice.Clear();
            numFilterMinSlots.Value = 0;

            // Chạy lại tìm kiếm (với các trường rỗng)
            btnSearch_Click(sender, e);
        }

        // --- HÀM MỚI: TÌM KIẾM KHI ẤN ENTER ---
        private void txtSearchDestination_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true; // Chặn tiếng "beep"
                btnSearch_Click(sender, e); // Gọi sự kiện click của nút Tìm
            }
        }


        // --- HÀM MỚI: ẨN/HIỆN PANEL LỌC NÂNG CAO ---
        private void btnToggleAdvancedSearch_Click(object sender, EventArgs e)
        {
            panelAdvancedSearch.Visible = !panelAdvancedSearch.Visible;
            btnToggleAdvancedSearch.Text = panelAdvancedSearch.Visible ? "Ẩn Lọc ▴" : "Lọc ▾";
        }


        private void btnAccount_Click(object sender, EventArgs e)
        {
            if (currentUser == null) { PromptLogin(); }
            else
            {
                tsmiProfile.Visible = !currentUser.IsAdmin;
                cmsAccountMenu.Show(btnAccount, new Point(0, btnAccount.Height));
            }
        }

        private void PromptLogin()
        {
            LoginSession.LoggedInUser = null;
            DialogResult loginResult;
            using (frmLogin loginForm = new frmLogin())
            {
                loginResult = loginForm.ShowDialog(this);
            }
            if (loginResult == DialogResult.OK && LoginSession.LoggedInUser != null)
            {
                currentUser = LoginSession.LoggedInUser;
                LoginSession.LoggedInUser = null;
                UpdateUIBasedOnLoginState();
                MessageBox.Show($"Đăng nhập thành công! Chào mừng {currentUser.Full_name}.", "Thông báo");
                RefreshTours();
            }
        }

        // *** SỬA LẠI: Thêm tham số confirm = true ***
        private void PerformLogout(bool confirm = true)
        {
            bool logout = false;
            if (confirm)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    logout = true;
                }
            }
            else
            {
                logout = true; // Bắt buộc logout
            }

            if (logout)
            {
                currentUser = null;
                UpdateUIBasedOnLoginState();
                if (confirm)
                {
                    MessageBox.Show("Bạn đã đăng xuất.", "Thông báo");
                }
                RefreshTours();
            }
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            sliderTimer.Stop();
            sliderTimer.Dispose();
            Application.ExitThread();
        }

        // --- SỰ KIỆN SIDEBAR ---
        private void btnManageTours_Click(object sender, EventArgs e) { OpenAdminForm<frmAdminTours>(); }
        private void btnManageDestinations_Click(object sender, EventArgs e) { OpenAdminForm<frmAdminDestinations>(); }
        private void btnManageBookings_Click(object sender, EventArgs e) { OpenAdminForm<frmAdminBookings>(); }
        private void btnManageUsers_Click(object sender, EventArgs e) { OpenAdminForm<frmAdminUsers>(); }
        private void btnTravelGuide_Click(object sender, EventArgs e) { OpenAdminForm<frmTravelGuide>(); }
        private void btnManageReports_Click(object sender, EventArgs e) { OpenAdminForm<frmAdminReports>(); }
        private void btnManageRatings_Click(object sender, EventArgs e) { OpenAdminForm<frmManageRatings>(); }


        private void OpenAdminForm<T>() where T : Form, new()
        {
            T adminForm = Application.OpenForms.OfType<T>().FirstOrDefault();
            if (adminForm == null)
            {
                adminForm = new T();
                adminForm.Owner = this;
                adminForm.Show();
            }
            else
            {
                adminForm.BringToFront();
                if (adminForm.WindowState == FormWindowState.Minimized)
                    adminForm.WindowState = FormWindowState.Normal;
            }
        }

        // --- LOGIC IMAGE SLIDER ---
        private int scrollSpeed = 1;
        private const int SLIDER_SPACING = 15;
        private const int SLIDER_IMG_WIDTH = 200;
        private const int SLIDER_IMG_HEIGHT = 112;

        private Image LoadImageFromFile(string relativeImagePath)
        {
            if (string.IsNullOrWhiteSpace(relativeImagePath))
                return CreatePlaceholderImage("No image path");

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
                    // Trả về ảnh "placeholder" nếu file không tồn tại
                    return CreatePlaceholderImage($"Not Found:\n{Path.GetFileName(relativeImagePath)}");
                }
            }
            catch (Exception ex)
            {
                return CreatePlaceholderImage($"Error:\n{ex.Message}");
            }
        }




        // *** HÀM HỖ TRỢ CHO LoadImageFromFile (Thêm vào) ***
        private Image CreatePlaceholderImage(string message)
        {
            Bitmap bmpNF = new Bitmap(SLIDER_IMG_WIDTH, SLIDER_IMG_HEIGHT);
            using (Graphics g = Graphics.FromImage(bmpNF))
            {
                g.Clear(Color.Gainsboro);
                g.DrawString(message, new Font("Arial", 8), Brushes.DarkRed, new RectangleF(5, 5, SLIDER_IMG_WIDTH - 10, SLIDER_IMG_HEIGHT - 10));
            }
            return bmpNF;
        }
        private void SetupImageSlider()
        {
            // *** TẢI 12 ẢNH (LẶP LẠI ẢNH CŨ) ***
            var imagesToLoad = new string[] {
        "Images/hanoi-hero.jpg", "Images/caobang-hero.jpg", "Images/danang-hero.jpg", "Images/haiphong-hero.jpg", "Images/hoabinh-hero.jpg",
          "Images/hue-hero.jpg", "Images/khanhhoa-hero.jpg", "Images/lamdong-hero.jpg", "Images/langson-hero.jpg", "Images/laocai-hero.jpg",
              "Images/ninhthuan-hero.jpg", "Images/phuyen-hero.jpg"
      };

            var picBoxes = new Guna.UI2.WinForms.Guna2PictureBox[] {
          picSlide1, picSlide2, picSlide3, picSlide4, picSlide5, picSlide6,
          picSlide7, picSlide8, picSlide9, picSlide10, picSlide11, picSlide12
      };

            for (int i = 0; i < picBoxes.Length; i++)
            {
                if (i < imagesToLoad.Length)
                    picBoxes[i].Image = LoadImageFromFile(imagesToLoad[i]);
                else
                    picBoxes[i].Image = LoadImageFromFile("Images / quangbinh - hero.jpg"); // Dự phòng nếu thiếu ảnh
            }

            // Sao chép sang panel 2
            panelImageSet2.Controls.Clear();
            panelImageSet2.Size = panelImageSet1.Size;
            panelImageSet2.BackColor = panelImageSet1.BackColor;

            foreach (Guna.UI2.WinForms.Guna2PictureBox pb in panelImageSet1.Controls.OfType<Guna.UI2.WinForms.Guna2PictureBox>().OrderBy(p => p.Left))
            {
                Guna.UI2.WinForms.Guna2PictureBox newPb = new Guna.UI2.WinForms.Guna2PictureBox();
                newPb.Image = pb.Image; newPb.Size = pb.Size; newPb.Location = pb.Location;
                newPb.BorderRadius = pb.BorderRadius; newPb.SizeMode = pb.SizeMode;
                panelImageSet2.Controls.Add(newPb);
            }

            // Đặt vị trí
            panelImageSet1.Location = new Point(0, (panelImageSliderViewport.Height - panelImageSet1.Height) / 2);
            panelImageSet2.Location = new Point(panelImageSet1.Width + SLIDER_SPACING, panelImageSet1.Top);

            sliderTimer.AutoReset = true;
            sliderTimer.SynchronizingObject = this; // Tự động Invoke về luồng UI
            if (!this.IsDisposed && !sliderTimer.Enabled)
                sliderTimer.Start();
        }


        private void sliderTimer_Tick(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (this.IsDisposed || !this.IsHandleCreated || !panelImageSet1.IsHandleCreated || !panelImageSet2.IsHandleCreated)
            {
                try { sliderTimer.Stop(); } catch { }
                return;
            }

            try
            {
                panelImageSet1.Left -= scrollSpeed;
                panelImageSet2.Left -= scrollSpeed;

                if (panelImageSet1.Right + SLIDER_SPACING <= 0) { panelImageSet1.Left = panelImageSet2.Right + SLIDER_SPACING; }
                if (panelImageSet2.Right + SLIDER_SPACING <= 0) { panelImageSet2.Left = panelImageSet1.Right + SLIDER_SPACING; }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Slider timer error: {ex.Message}");
            }
        }

        // --- HÀM XỬ LÝ MENU ---
        private void tsmiProfile_Click(object sender, EventArgs e)
        {
            if (currentUser != null && !currentUser.IsAdmin)
            {
                frmProfile profileForm = Application.OpenForms.OfType<frmProfile>().FirstOrDefault();
                if (profileForm == null)
                {
                    profileForm = new frmProfile(currentUser);
                    profileForm.Owner = this;
                    profileForm.FormClosed += (s, args) =>
                    {
                        // *** SỬA LẠI LOGIC: Lấy lại currentUser khi form Profile đóng ***
                        if (profileForm.DialogResult == DialogResult.OK && !this.IsDisposed)
                        {
                            var userBUS_temp = new UserBUS();
                            currentUser = userBUS_temp.GetUserById(currentUser.ID_user);
                            userBUS_temp.Dispose();
                            UpdateUIBasedOnLoginState();
                        }
                    };
                    profileForm.Show();
                }
                else
                {
                    profileForm.BringToFront();
                    if (profileForm.WindowState == FormWindowState.Minimized) profileForm.WindowState = FormWindowState.Normal;
                }
            }
        }

        private void tsmiLogout_Click(object sender, EventArgs e) { PerformLogout(); }


        // --- *** THÊM LẠI CÁC HÀM CONTROL BOX *** ---
        private void controlBox_Close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void controlBox_Minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void controlBox_Maximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void panelImageSliderViewport_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {

        }

        private void flpFeaturedTours_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnChatSupport_Click(object sender, EventArgs e)
        {
            using (var chat = new frmChatBot(LoginSession.LoggedInUser))
            {
                chat.ShowDialog(this);
            }
        }
    }
    public static class LoginSession { public static User_tour LoggedInUser { get; set; } = null; }
}
