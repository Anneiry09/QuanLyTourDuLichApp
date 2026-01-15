namespace QuanLyTourDuLich.GUI
{
    partial class frmIntroVideo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIntroVideo));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            btnSkip = new Guna.UI2.WinForms.Guna2Button();
            topBar = new Guna.UI2.WinForms.Guna2Panel();
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).BeginInit();
            topBar.SuspendLayout();
            SuspendLayout();
            // 
            // axWindowsMediaPlayer1
            // 
            axWindowsMediaPlayer1.Dock = DockStyle.Fill;
            axWindowsMediaPlayer1.Enabled = true;
            axWindowsMediaPlayer1.Location = new Point(0, 0);
            axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            axWindowsMediaPlayer1.OcxState = (AxHost.State)resources.GetObject("axWindowsMediaPlayer1.OcxState");
            axWindowsMediaPlayer1.Size = new Size(960, 540);
            axWindowsMediaPlayer1.TabIndex = 0;
            axWindowsMediaPlayer1.PlayStateChange += axWindowsMediaPlayer1_PlayStateChange;
            // 
            // btnSkip
            // 
            btnSkip.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSkip.Animated = true;
            btnSkip.BorderRadius = 16;
            btnSkip.CustomizableEdges = customizableEdges1;
            btnSkip.FillColor = Color.FromArgb(0, 0, 0, 180);
            btnSkip.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSkip.ForeColor = Color.White;
            btnSkip.Location = new Point(867, 0);
            btnSkip.Name = "btnSkip";
            btnSkip.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnSkip.Size = new Size(93, 32);
            btnSkip.TabIndex = 0;
            btnSkip.Text = "Bỏ qua ×";
            btnSkip.Click += btnSkip_Click;
            // 
            // topBar
            // 
            topBar.BackColor = Color.Transparent;
            topBar.Controls.Add(btnSkip);
            topBar.CustomizableEdges = customizableEdges3;
            topBar.Dock = DockStyle.Top;
            topBar.FillColor = Color.FromArgb(18, 18, 18, 18);
            topBar.Location = new Point(0, 0);
            topBar.Name = "topBar";
            topBar.ShadowDecoration.CustomizableEdges = customizableEdges4;
            topBar.Size = new Size(960, 31);
            topBar.TabIndex = 1;
            // 
            // frmIntroVideo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 540);
            Controls.Add(topBar);
            Controls.Add(axWindowsMediaPlayer1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmIntroVideo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Intro";
            Load += frmIntroVideo_Load;
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).EndInit();
            topBar.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private Guna.UI2.WinForms.Guna2Button btnSkip;
        private Guna.UI2.WinForms.Guna2Panel topBar;
    }
}
