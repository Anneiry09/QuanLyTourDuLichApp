namespace QuanLyTourDuLich.GUI
{
    partial class GuideDestinationCard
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            picDestination = new Guna.UI2.WinForms.Guna2PictureBox();
            lblDestinationName = new Label();
            panelMain = new Guna.UI2.WinForms.Guna2Panel();
            ((System.ComponentModel.ISupportInitialize)picDestination).BeginInit();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // picDestination
            // 
            picDestination.BorderRadius = 8;
            picDestination.CustomizableEdges = customizableEdges1;
            picDestination.Dock = DockStyle.Top;
            picDestination.ImageRotate = 0F;
            picDestination.Location = new Point(0, 0);
            picDestination.Margin = new Padding(4, 3, 4, 3);
            picDestination.Name = "picDestination";
            picDestination.ShadowDecoration.CustomizableEdges = customizableEdges2;
            picDestination.Size = new Size(200, 150);
            picDestination.SizeMode = PictureBoxSizeMode.StretchImage;
            picDestination.TabIndex = 0;
            picDestination.TabStop = false;
            // 
            // lblDestinationName
            // 
            lblDestinationName.BackColor = Color.White;
            lblDestinationName.Dock = DockStyle.Fill;
            lblDestinationName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblDestinationName.ForeColor = Color.FromArgb(15, 23, 42);
            lblDestinationName.Location = new Point(0, 150);
            lblDestinationName.Margin = new Padding(4, 0, 4, 0);
            lblDestinationName.Name = "lblDestinationName";
            lblDestinationName.Padding = new Padding(6);
            lblDestinationName.Size = new Size(200, 50);
            lblDestinationName.TabIndex = 1;
            lblDestinationName.Text = "Tên Điểm Đến";
            lblDestinationName.TextAlign = ContentAlignment.TopCenter;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.BorderColor = Color.FromArgb(226, 232, 240);
            panelMain.BorderRadius = 10;
            panelMain.BorderThickness = 1;
            panelMain.Controls.Add(lblDestinationName);
            panelMain.Controls.Add(picDestination);
            panelMain.CustomizableEdges = customizableEdges1;
            panelMain.Dock = DockStyle.Fill;
            panelMain.FillColor = Color.White;
            panelMain.Location = new Point(0, 0);
            panelMain.Margin = new Padding(4, 3, 4, 3);
            panelMain.Name = "panelMain";
            panelMain.ShadowDecoration.CustomizableEdges = customizableEdges2;
            panelMain.Size = new Size(200, 200);
            panelMain.TabIndex = 0;
            // 
            // GuideDestinationCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(panelMain);
            Cursor = Cursors.Hand;
            Margin = new Padding(5);
            Name = "GuideDestinationCard";
            Size = new Size(200, 200);
            ((System.ComponentModel.ISupportInitialize)picDestination).EndInit();
            panelMain.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panelMain;
        private System.Windows.Forms.Label lblDestinationName;
        private Guna.UI2.WinForms.Guna2PictureBox picDestination;
    }
}