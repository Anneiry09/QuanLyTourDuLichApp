namespace QuanLyTourDuLich.GUI
{
    partial class frmRating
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(components);
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            btnSubmit = new Guna.UI2.WinForms.Guna2Button();
            txtComment = new Guna.UI2.WinForms.Guna2TextBox();
            label3 = new Label();
            ratingStar = new Guna.UI2.WinForms.Guna2RatingStar();
            label2 = new Label();
            lblTourName = new Label();
            lblTitle = new Label();
            guna2ControlBox3 = new Guna.UI2.WinForms.Guna2ControlBox();
            guna2ControlBox2 = new Guna.UI2.WinForms.Guna2ControlBox();
            guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            guna2Panel1.SuspendLayout();
            SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            guna2BorderlessForm1.ContainerControl = this;
            guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // guna2Panel1
            // 
            guna2Panel1.BorderColor = Color.Gainsboro;
            guna2Panel1.BorderThickness = 1;
            guna2Panel1.Controls.Add(btnSubmit);
            guna2Panel1.Controls.Add(txtComment);
            guna2Panel1.Controls.Add(label3);
            guna2Panel1.Controls.Add(ratingStar);
            guna2Panel1.Controls.Add(label2);
            guna2Panel1.Controls.Add(lblTourName);
            guna2Panel1.Controls.Add(lblTitle);
            guna2Panel1.Controls.Add(guna2ControlBox3);
            guna2Panel1.Controls.Add(guna2ControlBox2);
            guna2Panel1.Controls.Add(guna2ControlBox1);
            guna2Panel1.CustomizableEdges = customizableEdges11;
            guna2Panel1.Dock = DockStyle.Fill;
            guna2Panel1.Location = new Point(0, 0);
            guna2Panel1.Margin = new Padding(4, 3, 4, 3);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges12;
            guna2Panel1.Size = new Size(525, 462);
            guna2Panel1.TabIndex = 0;
            // 
            // btnSubmit
            // 
            btnSubmit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSubmit.Animated = true;
            btnSubmit.BorderRadius = 6;
            btnSubmit.CustomizableEdges = customizableEdges1;
            btnSubmit.FillColor = Color.FromArgb(6, 182, 212);
            btnSubmit.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.HoverState.FillColor = Color.FromArgb(14, 165, 233);
            btnSubmit.Location = new Point(352, 396);
            btnSubmit.Margin = new Padding(4, 3, 4, 3);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnSubmit.Size = new Size(138, 46);
            btnSubmit.TabIndex = 7;
            btnSubmit.Text = "Gửi đánh giá";
            btnSubmit.Click += btnSubmit_Click;
            // 
            // txtComment
            // 
            txtComment.BorderColor = Color.Silver;
            txtComment.BorderRadius = 6;
            txtComment.CustomizableEdges = customizableEdges3;
            txtComment.DefaultText = "";
            txtComment.FocusedState.BorderColor = Color.FromArgb(6, 182, 212);
            txtComment.Font = new Font("Segoe UI", 9F);
            txtComment.HoverState.BorderColor = Color.FromArgb(14, 165, 233);
            txtComment.Location = new Point(35, 248);
            txtComment.Margin = new Padding(4, 3, 4, 3);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.PlaceholderText = "Hãy chia sẻ cảm nhận của bạn về chuyến đi...";
            txtComment.SelectedText = "";
            txtComment.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtComment.Size = new Size(455, 115);
            txtComment.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(71, 85, 105);
            label3.Location = new Point(31, 213);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(123, 17);
            label3.TabIndex = 5;
            label3.Text = "Bình luận (Nếu có):";
            // 
            // ratingStar
            // 
            ratingStar.BorderColor = Color.Gainsboro;
            ratingStar.Location = new Point(35, 156);
            ratingStar.Margin = new Padding(4, 3, 4, 3);
            ratingStar.Name = "ratingStar";
            ratingStar.RatingColor = Color.FromArgb(251, 191, 36);
            ratingStar.Size = new Size(210, 40);
            ratingStar.TabIndex = 4;
            ratingStar.ValueChanged += ratingStar_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(71, 85, 105);
            label2.Location = new Point(31, 121);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(165, 17);
            label2.TabIndex = 3;
            label2.Text = "Bạn đánh giá tour này (*):";
            // 
            // lblTourName
            // 
            lblTourName.AutoEllipsis = true;
            lblTourName.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            lblTourName.ForeColor = Color.FromArgb(71, 85, 105);
            lblTourName.Location = new Point(35, 75);
            lblTourName.Margin = new Padding(4, 0, 4, 0);
            lblTourName.Name = "lblTourName";
            lblTourName.Size = new Size(455, 27);
            lblTourName.TabIndex = 2;
            lblTourName.Text = "[Tên tour]";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(8, 145, 178);
            lblTitle.Location = new Point(29, 29);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(151, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Đánh giá Tour";
            // 
            // guna2ControlBox3
            // 
            guna2ControlBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2ControlBox3.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            guna2ControlBox3.CustomizableEdges = customizableEdges5;
            guna2ControlBox3.FillColor = Color.Transparent;
            guna2ControlBox3.IconColor = Color.Gray;
            guna2ControlBox3.Location = new Point(349, 3);
            guna2ControlBox3.Margin = new Padding(4, 3, 4, 3);
            guna2ControlBox3.Name = "guna2ControlBox3";
            guna2ControlBox3.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2ControlBox3.Size = new Size(52, 33);
            guna2ControlBox3.TabIndex = 0;
            // 
            // guna2ControlBox2
            // 
            guna2ControlBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2ControlBox2.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MaximizeBox;
            guna2ControlBox2.CustomizableEdges = customizableEdges7;
            guna2ControlBox2.FillColor = Color.Transparent;
            guna2ControlBox2.IconColor = Color.Gray;
            guna2ControlBox2.Location = new Point(409, 3);
            guna2ControlBox2.Margin = new Padding(4, 3, 4, 3);
            guna2ControlBox2.Name = "guna2ControlBox2";
            guna2ControlBox2.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2ControlBox2.Size = new Size(52, 33);
            guna2ControlBox2.TabIndex = 0;
            // 
            // guna2ControlBox1
            // 
            guna2ControlBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2ControlBox1.CustomizableEdges = customizableEdges9;
            guna2ControlBox1.FillColor = Color.Transparent;
            guna2ControlBox1.IconColor = Color.Gray;
            guna2ControlBox1.Location = new Point(469, 3);
            guna2ControlBox1.Margin = new Padding(4, 3, 4, 3);
            guna2ControlBox1.Name = "guna2ControlBox1";
            guna2ControlBox1.ShadowDecoration.CustomizableEdges = customizableEdges10;
            guna2ControlBox1.Size = new Size(52, 33);
            guna2ControlBox1.TabIndex = 0;
            // 
            // frmRating
            // 
            AcceptButton = btnSubmit;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(525, 462);
            Controls.Add(guna2Panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmRating";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đánh giá Tour";
            guna2Panel1.ResumeLayout(false);
            guna2Panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTourName;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2RatingStar ratingStar;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txtComment;
        private Guna.UI2.WinForms.Guna2Button btnSubmit;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox3;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox2;
    }
}

