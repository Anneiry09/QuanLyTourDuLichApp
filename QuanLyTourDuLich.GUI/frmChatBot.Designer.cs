namespace QuanLyTourDuLich.GUI
{
    partial class frmChatBot
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Guna.UI2.WinForms.Guna2Panel pnlTop;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblModel;
        private Guna.UI2.WinForms.Guna2ShadowForm shadowForm;
        private Guna.UI2.WinForms.Guna2DragControl dragTop;

        private System.Windows.Forms.RichTextBox rtbConversation;
        private Guna.UI2.WinForms.Guna2Panel pnlBottom;
        private Guna.UI2.WinForms.Guna2TextBox txtInput;
        private Guna.UI2.WinForms.Guna2Button btnSend;

        /// <summary>
        /// Clean up
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlTop = new Guna.UI2.WinForms.Guna2Panel();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblModel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            shadowForm = new Guna.UI2.WinForms.Guna2ShadowForm(components);
            dragTop = new Guna.UI2.WinForms.Guna2DragControl(components);
            rtbConversation = new RichTextBox();
            pnlBottom = new Guna.UI2.WinForms.Guna2Panel();
            txtInput = new Guna.UI2.WinForms.Guna2TextBox();
            btnSend = new Guna.UI2.WinForms.Guna2Button();
            guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            guna2ControlBox2 = new Guna.UI2.WinForms.Guna2ControlBox();
            guna2ControlBox3 = new Guna.UI2.WinForms.Guna2ControlBox();
            pnlTop.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(guna2ControlBox3);
            pnlTop.Controls.Add(guna2ControlBox2);
            pnlTop.Controls.Add(guna2ControlBox1);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblModel);
            pnlTop.CustomBorderColor = Color.Gainsboro;
            pnlTop.CustomBorderThickness = new Padding(0, 0, 0, 1);
            pnlTop.CustomizableEdges = customizableEdges7;
            pnlTop.Dock = DockStyle.Top;
            pnlTop.FillColor = Color.White;
            pnlTop.Location = new Point(8, 8);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(12, 8, 12, 8);
            pnlTop.ShadowDecoration.CustomizableEdges = customizableEdges8;
            pnlTop.Size = new Size(824, 48);
            pnlTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI Semibold", 11F);
            lblTitle.Location = new Point(16, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(194, 22);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Anneiry Travel • Chat hỗ trợ";
            // 
            // lblModel
            // 
            lblModel.BackColor = Color.Transparent;
            lblModel.Font = new Font("Segoe UI", 9F);
            lblModel.ForeColor = Color.DimGray;
            lblModel.Location = new Point(260, 14);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(60, 17);
            lblModel.TabIndex = 1;
            lblModel.Text = "AI: OpenAI";
            // 
            // shadowForm
            // 
            shadowForm.TargetForm = this;
            // 
            // dragTop
            // 
            dragTop.DockIndicatorTransparencyValue = 0.6D;
            dragTop.TargetControl = pnlTop;
            dragTop.UseTransparentDrag = true;
            // 
            // rtbConversation
            // 
            rtbConversation.BackColor = Color.White;
            rtbConversation.BorderStyle = BorderStyle.None;
            rtbConversation.Dock = DockStyle.Fill;
            rtbConversation.Font = new Font("Segoe UI", 10F);
            rtbConversation.Location = new Point(8, 56);
            rtbConversation.Margin = new Padding(0);
            rtbConversation.Name = "rtbConversation";
            rtbConversation.ReadOnly = true;
            rtbConversation.Size = new Size(824, 432);
            rtbConversation.TabIndex = 0;
            rtbConversation.Text = "";
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(txtInput);
            pnlBottom.Controls.Add(btnSend);
            pnlBottom.CustomBorderColor = Color.Gainsboro;
            pnlBottom.CustomBorderThickness = new Padding(1, 1, 0, 0);
            pnlBottom.CustomizableEdges = customizableEdges13;
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.FillColor = Color.White;
            pnlBottom.Location = new Point(8, 488);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(12, 10, 12, 10);
            pnlBottom.ShadowDecoration.CustomizableEdges = customizableEdges14;
            pnlBottom.Size = new Size(824, 64);
            pnlBottom.TabIndex = 1;
            // 
            // txtInput
            // 
            txtInput.BorderRadius = 10;
            txtInput.Cursor = Cursors.IBeam;
            txtInput.CustomizableEdges = customizableEdges9;
            txtInput.DefaultText = "";
            txtInput.DisabledState.BorderColor = Color.LightGray;
            txtInput.FocusedState.BorderColor = Color.SteelBlue;
            txtInput.Font = new Font("Segoe UI", 9F);
            txtInput.HoverState.BorderColor = Color.SteelBlue;
            txtInput.Location = new Point(12, 12);
            txtInput.Margin = new Padding(3, 4, 3, 4);
            txtInput.Name = "txtInput";
            txtInput.PlaceholderForeColor = Color.Silver;
            txtInput.PlaceholderText = "Nhập câu hỏi… (ví dụ: Tìm tour Đà Nẵng tháng 12 dưới 5 triệu)";
            txtInput.SelectedText = "";
            txtInput.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtInput.Size = new Size(640, 40);
            txtInput.TabIndex = 0;
            // 
            // btnSend
            // 
            btnSend.Animated = true;
            btnSend.BorderRadius = 10;
            btnSend.CustomizableEdges = customizableEdges11;
            btnSend.FillColor = Color.FromArgb(0, 120, 215);
            btnSend.Font = new Font("Segoe UI Semibold", 10F);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(664, 12);
            btnSend.Name = "btnSend";
            btnSend.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnSend.Size = new Size(160, 40);
            btnSend.TabIndex = 1;
            btnSend.Text = "Gửi";
            btnSend.Click += btnSend_Click;
            // 
            // guna2ControlBox1
            // 
            guna2ControlBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2ControlBox1.BackColor = Color.White;
            guna2ControlBox1.BackgroundImageLayout = ImageLayout.Center;
            guna2ControlBox1.CustomizableEdges = customizableEdges5;
            guna2ControlBox1.FillColor = Color.White;
            guna2ControlBox1.IconColor = Color.Black;
            guna2ControlBox1.Location = new Point(779, 0);
            guna2ControlBox1.Name = "guna2ControlBox1";
            guna2ControlBox1.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2ControlBox1.Size = new Size(45, 29);
            guna2ControlBox1.TabIndex = 2;
            // 
            // guna2ControlBox2
            // 
            guna2ControlBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2ControlBox2.BackColor = Color.White;
            guna2ControlBox2.BackgroundImageLayout = ImageLayout.Center;
            guna2ControlBox2.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MaximizeBox;
            guna2ControlBox2.CustomizableEdges = customizableEdges3;
            guna2ControlBox2.FillColor = Color.White;
            guna2ControlBox2.IconColor = Color.Black;
            guna2ControlBox2.Location = new Point(738, 0);
            guna2ControlBox2.Name = "guna2ControlBox2";
            guna2ControlBox2.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2ControlBox2.Size = new Size(45, 29);
            guna2ControlBox2.TabIndex = 2;
            // 
            // guna2ControlBox3
            // 
            guna2ControlBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2ControlBox3.BackColor = Color.White;
            guna2ControlBox3.BackgroundImageLayout = ImageLayout.Center;
            guna2ControlBox3.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            guna2ControlBox3.CustomizableEdges = customizableEdges1;
            guna2ControlBox3.FillColor = Color.White;
            guna2ControlBox3.IconColor = Color.Black;
            guna2ControlBox3.Location = new Point(698, 0);
            guna2ControlBox3.Name = "guna2ControlBox3";
            guna2ControlBox3.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2ControlBox3.Size = new Size(45, 29);
            guna2ControlBox3.TabIndex = 2;
            // 
            // frmChatBot
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(840, 560);
            Controls.Add(rtbConversation);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmChatBot";
            Padding = new Padding(8);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chat hỗ trợ";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox3;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox2;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
    }
}
