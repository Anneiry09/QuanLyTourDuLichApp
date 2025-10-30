namespace QuanLyTourDuLich.GUI
{
    partial class TourCardControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) { components.Dispose(); }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            this.panelInfo = new Guna.UI2.WinForms.Guna2Panel(); // Guna Panel
            this.btnDetails = new Guna.UI2.WinForms.Guna2Button(); // Guna Button
            this.lblPrice = new Guna.UI2.WinForms.Guna2HtmlLabel(); // Guna HtmlLabel (cho phép xuống dòng tốt hơn)
            this.lblStartDate = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblDestination = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTourName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.picTourImage = new Guna.UI2.WinForms.Guna2PictureBox(); // Guna PictureBox
            //this.guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this.components); // Thêm đổ bóng cho UserControl
            this.panelInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTourImage)).BeginInit();
            this.SuspendLayout();
            //
            // panelInfo
            //
            this.panelInfo.Controls.Add(this.btnDetails);
            this.panelInfo.Controls.Add(this.lblPrice);
            this.panelInfo.Controls.Add(this.lblStartDate);
            this.panelInfo.Controls.Add(this.lblDestination);
            this.panelInfo.Controls.Add(this.lblTourName);
            this.panelInfo.CustomizableEdges = customizableEdges1;
            this.panelInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelInfo.Location = new System.Drawing.Point(0, 140);
            this.panelInfo.Name = "panelInfo";
            this.panelInfo.Padding = new System.Windows.Forms.Padding(10); // Padding
            this.panelInfo.ShadowDecoration.CustomizableEdges = customizableEdges2;
            this.panelInfo.Size = new System.Drawing.Size(248, 158); // Kích thước phần text
            this.panelInfo.TabIndex = 1;
            //
            // btnDetails
            //
            this.btnDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDetails.Animated = true;
            this.btnDetails.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(182)))), ((int)(((byte)(212))))); // Màu viền brand
            this.btnDetails.BorderRadius = 6;
            this.btnDetails.BorderThickness = 1;
            this.btnDetails.CustomizableEdges = customizableEdges3;
            this.btnDetails.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDetails.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDetails.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDetails.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDetails.FillColor = System.Drawing.Color.WhiteSmoke; // Nền ghost
            this.btnDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(145)))), ((int)(((byte)(178))))); // Màu chữ brand-600
            this.btnDetails.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(249)))), ((int)(((byte)(255))))); // Hover
            this.btnDetails.Location = new System.Drawing.Point(135, 117); // Vị trí
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.ShadowDecoration.CustomizableEdges = customizableEdges4;
            this.btnDetails.Size = new System.Drawing.Size(100, 30); // Kích thước
            this.btnDetails.TabIndex = 5;
            this.btnDetails.Text = "Xem chi tiết";
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);
            //
            // lblPrice
            //
            this.lblPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(182)))), ((int)(((byte)(212)))));
            this.lblPrice.Location = new System.Drawing.Point(13, 120); // Vị trí
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(90, 23); // Kích thước tự động
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "Giá Tour";
            //
            // lblStartDate
            //
            this.lblStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblStartDate.Location = new System.Drawing.Point(13, 85); // Vị trí
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(53, 15);
            this.lblStartDate.TabIndex = 3;
            this.lblStartDate.Text = "Ngày đi:";
            //
            // lblDestination
            //
            this.lblDestination.BackColor = System.Drawing.Color.Transparent;
            this.lblDestination.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblDestination.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDestination.Location = new System.Drawing.Point(13, 64); // Vị trí
            this.lblDestination.Name = "lblDestination";
            this.lblDestination.Size = new System.Drawing.Size(61, 15);
            this.lblDestination.TabIndex = 2;
            this.lblDestination.Text = "Điểm đến:";
            //
            // lblTourName
            //
            this.lblTourName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTourName.BackColor = System.Drawing.Color.Transparent;
            this.lblTourName.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblTourName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTourName.Location = new System.Drawing.Point(13, 13); // Vị trí
            this.lblTourName.Name = "lblTourName";
            this.lblTourName.Size = new System.Drawing.Size(222, 40); // Cho phép 2 dòng
            this.lblTourName.TabIndex = 1;
            this.lblTourName.Text = "Tên Tour";
            this.lblTourName.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft; // Căn trái
            //
            // picTourImage
            //
            this.picTourImage.BackColor = System.Drawing.Color.Gainsboro;
            this.picTourImage.BorderRadius = 5; // Bo góc ảnh nhẹ
            this.picTourImage.CustomizableEdges = customizableEdges1; // Đặt lại nếu cần
            this.picTourImage.Dock = System.Windows.Forms.DockStyle.Top;
            this.picTourImage.ImageRotate = 0F;
            this.picTourImage.Location = new System.Drawing.Point(0, 0);
            this.picTourImage.Name = "picTourImage";
            this.picTourImage.ShadowDecoration.CustomizableEdges = customizableEdges2; // Đặt lại nếu cần
            this.picTourImage.Size = new System.Drawing.Size(248, 140);
            this.picTourImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage; // <-- Thay đổi ở đây
            this.picTourImage.TabIndex = 0;
            this.picTourImage.TabStop = false;
            //
            // TourCardControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
           // this.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240))))); // Màu viền --stroke
            //this.BorderRadius = 8; // Bo góc User Control
            //this.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom; // Không dùng border style cũ
            //this.BorderThickness = 1; // Độ dày viền
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.picTourImage);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Margin = new System.Windows.Forms.Padding(10);
            this.Name = "TourCardControl";
            this.Size = new System.Drawing.Size(248, 298); // Kích thước tổng thể
                                                           // Bật hiệu ứng đổ bóng
            //this.guna2ShadowForm1.SetShadowForm(this);
            this.panelInfo.ResumeLayout(false);
            this.panelInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTourImage)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        // Khai báo các control Guna
        private Guna.UI2.WinForms.Guna2Panel panelInfo;
        private Guna.UI2.WinForms.Guna2Button btnDetails;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPrice;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblStartDate;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblDestination;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTourName;
        private Guna.UI2.WinForms.Guna2PictureBox picTourImage;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;// Biến đổ bóng
       
    }
}