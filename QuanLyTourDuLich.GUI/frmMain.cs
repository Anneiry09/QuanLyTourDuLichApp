using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace QuanLyTourDuLich.GUI
{
    public static class LoginSession { public static User_tour LoggedInUser { get; set; } = null; }

    public partial class frmMain : Form
    {
        private User_tour currentUser = null;
        private TourBUS tourBUS;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl_TopMost;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl_Header;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl_Search;

        public frmMain()
        {
            InitializeComponent();
            tourBUS = new TourBUS();
            guna2DragControl_TopMost = new Guna.UI2.WinForms.Guna2DragControl(this.panelTopMost);
            guna2DragControl_Header = new Guna.UI2.WinForms.Guna2DragControl(this.panelHeader);
            guna2DragControl_Search = new Guna.UI2.WinForms.Guna2DragControl(this.panelSearch);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            UpdateUIBasedOnLoginState();
            LoadFeaturedTours();
            SetupImageSlider();
        }

        public void RefreshTours()
        {
            if (flpFeaturedTours.InvokeRequired) { flpFeaturedTours.Invoke(new MethodInvoker(LoadFeaturedTours)); }
            else { LoadFeaturedTours(); }
        }

        private void UpdateUIBasedOnLoginState()
        {
            if (currentUser != null)
            {
                panelSidebar.Visible = currentUser.IsAdmin;
                btnAccount.Text = GetLastName(currentUser.Full_name);
                btnLogout.Visible = false;
                toolStripStatusLabelUser.Text = $"User: {currentUser.Username} | Role: {(currentUser.IsAdmin ? "Admin" : "User")}";
            }
            else
            {
                btnAccount.Text = "Đăng nhập";
                btnLogout.Visible = false;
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


        private void LoadFeaturedTours()
        {
            flpFeaturedTours.SuspendLayout();
            flpFeaturedTours.Controls.Clear();
            try
            {
                List<Tours> featuredTours = tourBUS.GetAllTours();
                if (featuredTours != null && featuredTours.Count > 0)
                {
                    foreach (var tour in featuredTours)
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
                    Label lblNoTours = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Text = "Hiện chưa có tour nào." };
                    flpFeaturedTours.Controls.Add(lblNoTours);
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh sách tour: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { flpFeaturedTours.ResumeLayout(true); }
        }

        // --- *** CẬP NHẬT HÀM NÀY *** ---
        private void TourCard_DetailsButtonClicked(object sender, TourCardControl.TourEventArgs e)
        {
            if (sender is TourCardControl card && e.Tour != null)
            {
                Tours selectedTour = e.Tour;
                if (currentUser == null)
                {
                    MessageBox.Show("Vui lòng đăng nhập để xem chi tiết tour.", "Yêu cầu đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PromptLogin();
                }
                else
                {
                    bool sliderWasRunning = sliderTimer.Enabled;
                    sliderTimer.Stop();

                    using (frmTourDetails detailsForm = new frmTourDetails(selectedTour, currentUser))
                    {
                        DialogResult result = detailsForm.ShowDialog(this);

                        // Nếu đặt tour OK (đã qua bước chờ) HOẶC user bị lỗi (Abort)
                        if (result == DialogResult.OK || result == DialogResult.Abort)
                        {
                            RefreshTours(); // Tải lại tour để cập nhật số chỗ
                        }

                        if (result == DialogResult.Abort) // Nếu user bị lỗi (vd: null)
                        {
                            PerformLogout();
                            PromptLogin();
                        }
                    }

                    if (sliderWasRunning && !this.IsDisposed) { sliderTimer.Start(); }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchDestination.Text.Trim();
            flpFeaturedTours.SuspendLayout();
            flpFeaturedTours.Controls.Clear();
            try
            {
                List<Tours> searchResults = tourBUS.SearchTours(keyword);
                if (searchResults != null && searchResults.Count > 0)
                {
                    foreach (var tour in searchResults)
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
                    Label lblNoResults = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Text = "Không tìm thấy tour nào khớp." };
                    flpFeaturedTours.Controls.Add(lblNoResults);
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tìm kiếm tour: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { flpFeaturedTours.ResumeLayout(true); }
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
            bool sliderWasRunning = sliderTimer.Enabled;
            sliderTimer.Stop();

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

            if (sliderWasRunning && !this.IsDisposed) { sliderTimer.Start(); }
        }

        private void PerformLogout()
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                currentUser = null;
                UpdateUIBasedOnLoginState();
                MessageBox.Show("Bạn đã đăng xuất.", "Thông báo");
                RefreshTours();
            }
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e) { Application.ExitThread(); }

        // --- SỰ KIỆN SIDEBAR ---
        private void btnManageTours_Click(object sender, EventArgs e) { OpenAdminForm<frmAdminTours>(); }
        private void btnManageDestinations_Click(object sender, EventArgs e) { OpenAdminForm<frmAdminDestinations>(); }
        private void btnManageBookings_Click(object sender, EventArgs e) { OpenAdminForm<frmAdminBookings>(); }
        private void btnManageUsers_Click(object sender, EventArgs e) { OpenAdminForm<frmAdminUsers>(); }

        private void OpenAdminForm<T>() where T : Form, new()
        {
            bool sliderWasRunning = sliderTimer.Enabled;
            sliderTimer.Stop();

            T adminForm = Application.OpenForms.OfType<T>().FirstOrDefault();
            if (adminForm == null)
            {
                adminForm = new T();
                adminForm.Owner = this;
                adminForm.FormClosed += (s, args) => {
                    if (sliderWasRunning && !this.IsDisposed) sliderTimer.Start();
                };
                adminForm.Show();
            }
            else
            {
                adminForm.BringToFront();
                if (adminForm.WindowState == FormWindowState.Minimized)
                    adminForm.WindowState = FormWindowState.Normal;
                if (sliderWasRunning && !this.IsDisposed) sliderTimer.Start();
            }
        }

        // --- Sự kiện ControlBox ---
        private void guna2ControlBox3_Click(object sender, EventArgs e) { Application.Exit(); }
        private void guna2ControlBox2_Click(object sender, EventArgs e) { this.WindowState = this.WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized; }
        private void guna2ControlBox1_Click(object sender, EventArgs e) { this.WindowState = FormWindowState.Minimized; }

        // --- LOGIC IMAGE SLIDER ---
        private int scrollSpeed = 1;
        private const int SLIDER_SPACING = 15;
        private const int SLIDER_IMG_WIDTH = 200;
        private const int SLIDER_IMG_HEIGHT = 112;

        private Image LoadImageFromFile(string filePath)
        {
            try { string fullPath = Path.Combine(Application.StartupPath, filePath); if (File.Exists(fullPath)) { using (var bmpTemp = new Bitmap(fullPath)) { return new Bitmap(bmpTemp); } } else { /* Placeholder Not Found */ Bitmap bmpNF = new Bitmap(SLIDER_IMG_WIDTH, SLIDER_IMG_HEIGHT); using (Graphics g = Graphics.FromImage(bmpNF)) { g.Clear(Color.Gainsboro); g.DrawString("Ảnh lỗi:\n" + Path.GetFileName(filePath), new Font("Arial", 8), Brushes.DarkRed, new RectangleF(5, 5, SLIDER_IMG_WIDTH - 10, SLIDER_IMG_HEIGHT - 10)); } return bmpNF; } } catch (Exception ex) { /* Placeholder Error */ Bitmap bmpE = new Bitmap(SLIDER_IMG_WIDTH, SLIDER_IMG_HEIGHT); using (Graphics g = Graphics.FromImage(bmpE)) { g.Clear(Color.LightPink); g.DrawString("Lỗi tải ảnh:\n" + ex.Message, new Font("Arial", 8), Brushes.DarkRed, new RectangleF(5, 5, SLIDER_IMG_WIDTH - 10, SLIDER_IMG_HEIGHT - 10)); } return bmpE; }
        }
        private void SetupImageSlider()
        {
            picSlide1.Image = LoadImageFromFile("Images/slide1.jpg");
            picSlide2.Image = LoadImageFromFile("Images/slide2.jpg");
            picSlide3.Image = LoadImageFromFile("ImagesS/slide3.jpg");
            picSlide4.Image = LoadImageFromFile("Images/slide4.jpg");
            picSlide5.Image = LoadImageFromFile("Images/slide5.jpg");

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

            panelImageSet1.Location = new Point(0, (panelImageSliderViewport.Height - panelImageSet1.Height) / 2);
            panelImageSet2.Location = new Point(panelImageSet1.Width + SLIDER_SPACING, panelImageSet1.Top);
            if (!this.IsDisposed && !sliderTimer.Enabled) sliderTimer.Start();
        }
        private void sliderTimer_Tick(object sender, EventArgs e)
        {
            if (!this.IsDisposed && this.Handle != IntPtr.Zero && panelImageSet1.IsHandleCreated && panelImageSet2.IsHandleCreated)
            {
                try
                {
                    panelImageSet1.Left -= scrollSpeed;
                    panelImageSet2.Left -= scrollSpeed;

                    if (panelImageSet1.Right + SLIDER_SPACING <= 0) { panelImageSet1.Left = panelImageSet2.Right + SLIDER_SPACING; }
                    if (panelImageSet2.Right + SLIDER_SPACING <= 0) { panelImageSet2.Left = panelImageSet1.Right + SLIDER_SPACING; }
                }
                catch { }
            }
        }

        // --- HÀM XỬ LÝ MENU ---
        private void tsmiProfile_Click(object sender, EventArgs e)
        {
            if (currentUser != null && !currentUser.IsAdmin)
            {
                bool sliderWasRunning = sliderTimer.Enabled; sliderTimer.Stop();
                frmProfile profileForm = Application.OpenForms.OfType<frmProfile>().FirstOrDefault();
                if (profileForm == null)
                {
                    profileForm = new frmProfile(currentUser);
                    profileForm.Owner = this;
                    profileForm.FormClosed += (s, args) => {
                        if (!this.IsDisposed) UpdateUIBasedOnLoginState();
                        if (sliderWasRunning && !this.IsDisposed) sliderTimer.Start();
                    };
                    profileForm.Show();
                }
                else
                {
                    profileForm.BringToFront();
                    if (profileForm.WindowState == FormWindowState.Minimized) profileForm.WindowState = FormWindowState.Normal;
                    if (sliderWasRunning && !this.IsDisposed) sliderTimer.Start();
                }
            }
        }

        private void tsmiLogout_Click(object sender, EventArgs e) { PerformLogout(); }
    }
}