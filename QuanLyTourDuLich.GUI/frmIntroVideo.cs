using System;
using System.IO;
using System.Windows.Forms;
using AxWMPLib;
using Guna.UI2.WinForms;
using System.Drawing;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmIntroVideo : Form
    {
        private readonly string _videoPath;

        public frmIntroVideo(string videoPath)
        {
            InitializeComponent();
            _videoPath = videoPath;
        }

        private void frmIntroVideo_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            if (File.Exists(_videoPath))
            {
                axWindowsMediaPlayer1.URL = _videoPath;
                axWindowsMediaPlayer1.uiMode = "none";
                axWindowsMediaPlayer1.stretchToFit = true;
                axWindowsMediaPlayer1.Ctlcontrols.play();
            }
            else
            {
                this.Close();
                return;
            }
        }
        private void btnSkip_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void axWindowsMediaPlayer1_PlayStateChange(object sender, _WMPOCXEvents_PlayStateChangeEvent e)
        {
            if (e.newState == 8)
            {
                this.Close();
            }
        }
    }
}
