namespace QuanLyTourDuLich.GUI
{
    partial class frmTravelGuide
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
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges27 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges28 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges23 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges24 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges25 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges26 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges21 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges22 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges19 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges20 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges17 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges18 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            label1 = new Label();
            guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            btnMinimize = new Guna.UI2.WinForms.Guna2ControlBox();
            btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            panelSliderContainer = new Guna.UI2.WinForms.Guna2Panel();
            panelSlider = new FlowLayoutPanel();
            panelDetails = new Guna.UI2.WinForms.Guna2Panel();
            panelDetailsContent = new Guna.UI2.WinForms.Guna2Panel();
            label3 = new Label();
            flpTours = new FlowLayoutPanel();
            lblSelectedDescription = new Label();
            lblSelectedName = new Label();
            picSelectedImage = new Guna.UI2.WinForms.Guna2PictureBox();
            lblPrompt = new Label();
            guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(components);
            panelHeader.SuspendLayout();
            panelSliderContainer.SuspendLayout();
            panelDetails.SuspendLayout();
            panelDetailsContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSelectedImage).BeginInit();
            SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            guna2BorderlessForm1.ContainerControl = this;
            guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(label1);
            panelHeader.Controls.Add(guna2ControlBox1);
            panelHeader.Controls.Add(btnMinimize);
            panelHeader.Controls.Add(btnClose);
            panelHeader.CustomBorderColor = Color.FromArgb(226, 232, 240);
            panelHeader.CustomBorderThickness = new Padding(0, 0, 0, 1);
            panelHeader.CustomizableEdges = customizableEdges27;
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.ShadowDecoration.CustomizableEdges = customizableEdges28;
            panelHeader.Size = new Size(1100, 50);
            panelHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(15, 23, 42);
            label1.Location = new Point(20, 12);
            label1.Name = "label1";
            label1.Size = new Size(166, 25);
            label1.TabIndex = 0;
            label1.Text = "Cẩm nang du lịch";
            // 
            // guna2ControlBox1
            // 
            guna2ControlBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2ControlBox1.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MaximizeBox;
            guna2ControlBox1.CustomizableEdges = customizableEdges3;
            guna2ControlBox1.FillColor = Color.White;
            guna2ControlBox1.IconColor = Color.Black;
            guna2ControlBox1.Location = new Point(1001, 9);
            guna2ControlBox1.Name = "guna2ControlBox1";
            guna2ControlBox1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2ControlBox1.Size = new Size(45, 29);
            guna2ControlBox1.TabIndex = 3;
            // 
            // btnMinimize
            // 
            btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimize.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            btnMinimize.CustomizableEdges = customizableEdges23;
            btnMinimize.FillColor = Color.White;
            btnMinimize.IconColor = Color.FromArgb(100, 116, 139);
            btnMinimize.Location = new Point(950, 9);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.ShadowDecoration.CustomizableEdges = customizableEdges24;
            btnMinimize.Size = new Size(45, 29);
            btnMinimize.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.CustomizableEdges = customizableEdges25;
            btnClose.FillColor = Color.White;
            btnClose.HoverState.FillColor = Color.FromArgb(254, 226, 226);
            btnClose.HoverState.IconColor = Color.FromArgb(220, 38, 38);
            btnClose.IconColor = Color.FromArgb(100, 116, 139);
            btnClose.Location = new Point(1052, 9);
            btnClose.Name = "btnClose";
            btnClose.ShadowDecoration.CustomizableEdges = customizableEdges26;
            btnClose.Size = new Size(45, 29);
            btnClose.TabIndex = 1;
            btnClose.Click += btnClose_Click;
            // 
            // panelSliderContainer
            // 
            panelSliderContainer.Controls.Add(panelSlider);
            panelSliderContainer.CustomBorderColor = Color.FromArgb(226, 232, 240);
            panelSliderContainer.CustomBorderThickness = new Padding(0, 0, 0, 1);
            panelSliderContainer.CustomizableEdges = customizableEdges21;
            panelSliderContainer.Dock = DockStyle.Top;
            panelSliderContainer.FillColor = Color.FromArgb(248, 250, 252);
            panelSliderContainer.Location = new Point(0, 50);
            panelSliderContainer.Name = "panelSliderContainer";
            panelSliderContainer.Padding = new Padding(10, 15, 10, 15);
            panelSliderContainer.ShadowDecoration.CustomizableEdges = customizableEdges22;
            panelSliderContainer.Size = new Size(1100, 230);
            panelSliderContainer.TabIndex = 1;
            // 
            // panelSlider
            // 
            panelSlider.AutoScroll = true;
            panelSlider.BackColor = Color.Transparent;
            panelSlider.Dock = DockStyle.Fill;
            panelSlider.Location = new Point(10, 15);
            panelSlider.Name = "panelSlider";
            panelSlider.Size = new Size(1080, 200);
            panelSlider.TabIndex = 0;
            panelSlider.WrapContents = false;
            // 
            // panelDetails
            // 
            panelDetails.AutoScroll = true;
            panelDetails.Controls.Add(panelDetailsContent);
            panelDetails.Controls.Add(lblPrompt);
            panelDetails.CustomizableEdges = customizableEdges19;
            panelDetails.Dock = DockStyle.Fill;
            panelDetails.Location = new Point(0, 280);
            panelDetails.Name = "panelDetails";
            panelDetails.Padding = new Padding(20);
            panelDetails.ShadowDecoration.CustomizableEdges = customizableEdges20;
            panelDetails.Size = new Size(1100, 470);
            panelDetails.TabIndex = 3;
            // 
            // panelDetailsContent
            // 
            panelDetailsContent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelDetailsContent.BackColor = Color.White;
            panelDetailsContent.BorderRadius = 12;
            panelDetailsContent.Controls.Add(label3);
            panelDetailsContent.Controls.Add(flpTours);
            panelDetailsContent.Controls.Add(lblSelectedDescription);
            panelDetailsContent.Controls.Add(lblSelectedName);
            panelDetailsContent.Controls.Add(picSelectedImage);
            panelDetailsContent.CustomizableEdges = customizableEdges17;
            panelDetailsContent.Location = new Point(0, 6);
            panelDetailsContent.Name = "panelDetailsContent";
            panelDetailsContent.Padding = new Padding(20);
            panelDetailsContent.ShadowDecoration.CustomizableEdges = customizableEdges18;
            panelDetailsContent.Size = new Size(1079, 767);
            panelDetailsContent.TabIndex = 1;
            panelDetailsContent.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(15, 23, 42);
            label3.Location = new Point(29, 442);
            label3.Name = "label3";
            label3.Size = new Size(187, 21);
            label3.TabIndex = 3;
            label3.Text = "Các tour du lịch nổi bật";
            // 
            // flpTours
            // 
            flpTours.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpTours.AutoScroll = true;
            flpTours.BackColor = Color.White;
            flpTours.Location = new Point(32, 475);
            flpTours.Name = "flpTours";
            flpTours.Padding = new Padding(5);
            flpTours.Size = new Size(1015, 250);
            flpTours.TabIndex = 4;
            flpTours.WrapContents = false;
            // 
            // lblSelectedDescription
            // 
            lblSelectedDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSelectedDescription.BackColor = Color.White;
            lblSelectedDescription.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSelectedDescription.ForeColor = Color.FromArgb(51, 65, 85);
            lblSelectedDescription.Location = new Point(455, 60);
            lblSelectedDescription.Name = "lblSelectedDescription";
            lblSelectedDescription.Size = new Size(624, 339);
            lblSelectedDescription.TabIndex = 2;
            lblSelectedDescription.Text = "Mô tả chi tiết về địa điểm du lịch này...";
            // 
            // lblSelectedName
            // 
            lblSelectedName.AutoSize = true;
            lblSelectedName.BackColor = Color.White;
            lblSelectedName.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectedName.ForeColor = Color.FromArgb(15, 23, 42);
            lblSelectedName.Location = new Point(455, 17);
            lblSelectedName.Name = "lblSelectedName";
            lblSelectedName.Size = new Size(176, 30);
            lblSelectedName.TabIndex = 0;
            lblSelectedName.Text = "Tên địa điểm lớn";
            // 
            // picSelectedImage
            // 
            picSelectedImage.BorderRadius = 10;
            picSelectedImage.CustomizableEdges = customizableEdges15;
            picSelectedImage.ImageRotate = 0F;
            picSelectedImage.Location = new Point(10, 0);
            picSelectedImage.Name = "picSelectedImage";
            picSelectedImage.ShadowDecoration.CustomizableEdges = customizableEdges16;
            picSelectedImage.Size = new Size(439, 399);
            picSelectedImage.SizeMode = PictureBoxSizeMode.StretchImage;
            picSelectedImage.TabIndex = 1;
            picSelectedImage.TabStop = false;
            // 
            // lblPrompt
            // 
            lblPrompt.Anchor = AnchorStyles.None;
            lblPrompt.AutoSize = true;
            lblPrompt.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrompt.ForeColor = Color.FromArgb(100, 116, 139);
            lblPrompt.Location = new Point(397, 1118);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(306, 21);
            lblPrompt.TabIndex = 4;
            lblPrompt.Text = "Chọn một địa điểm từ thanh trượt bên trên";
            // 
            // guna2DragControl1
            // 
            guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            guna2DragControl1.TargetControl = panelHeader;
            guna2DragControl1.UseTransparentDrag = true;
            // 
            // frmTravelGuide
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1100, 750);
            Controls.Add(panelDetails);
            Controls.Add(panelSliderContainer);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmTravelGuide";
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmTravelGuide";
            Load += frmTravelGuide_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelSliderContainer.ResumeLayout(false);
            panelDetails.ResumeLayout(false);
            panelDetails.PerformLayout();
            panelDetailsContent.ResumeLayout(false);
            panelDetailsContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSelectedImage).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2Panel panelHeader;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Panel panelSliderContainer;
        // *** XÓA 2 NÚT KHỎI KHAI BÁO ***
        // private Guna.UI2.WinForms.Guna2Button btnScrollLeft;
        // private Guna.UI2.WinForms.Guna2Button btnScrollRight;
        private Guna.UI2.WinForms.Guna2Panel panelDetails;
        private Guna.UI2.WinForms.Guna2PictureBox picSelectedImage;
        private System.Windows.Forms.Label lblSelectedName;
        private System.Windows.Forms.Label lblSelectedDescription;
        private System.Windows.Forms.FlowLayoutPanel flpTours;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPrompt;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private Guna.UI2.WinForms.Guna2ControlBox btnMinimize;
        private Guna.UI2.WinForms.Guna2ControlBox btnClose;
        private System.Windows.Forms.FlowLayoutPanel panelSlider;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private Guna.UI2.WinForms.Guna2Panel panelDetailsContent; // <<< THÊM KHAI BÁO
    }
}