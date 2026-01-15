namespace QuanLyTourDuLich.GUI
{
    partial class frmManageRatings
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(components);
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            dgvRatings = new Guna.UI2.WinForms.Guna2DataGridView();
            colTourName = new DataGridViewTextBoxColumn();
            colUserName = new DataGridViewTextBoxColumn();
            colRatingScore = new DataGridViewTextBoxColumn();
            colComment = new DataGridViewTextBoxColumn();
            colRatingDate = new DataGridViewTextBoxColumn();
            guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            lblTitle = new Label();
            guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRatings).BeginInit();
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
            guna2Panel1.Controls.Add(dgvRatings);
            guna2Panel1.Controls.Add(guna2ControlBox1);
            guna2Panel1.Controls.Add(lblTitle);
            guna2Panel1.CustomizableEdges = customizableEdges3;
            guna2Panel1.Dock = DockStyle.Fill;
            guna2Panel1.Location = new Point(0, 0);
            guna2Panel1.Margin = new Padding(4, 3, 4, 3);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2Panel1.Size = new Size(933, 577);
            guna2Panel1.TabIndex = 0;
            // 
            // dgvRatings
            // 
            dgvRatings.AllowUserToAddRows = false;
            dgvRatings.AllowUserToDeleteRows = false;
            dgvRatings.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dgvRatings.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRatings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRatings.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvRatings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRatings.ColumnHeadersHeight = 35;
            dgvRatings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvRatings.Columns.AddRange(new DataGridViewColumn[] { colTourName, colUserName, colRatingScore, colComment, colRatingDate });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRatings.DefaultCellStyle = dataGridViewCellStyle3;
            dgvRatings.GridColor = Color.FromArgb(224, 224, 224);
            dgvRatings.Location = new Point(35, 81);
            dgvRatings.Margin = new Padding(4, 3, 4, 3);
            dgvRatings.MultiSelect = false;
            dgvRatings.Name = "dgvRatings";
            dgvRatings.ReadOnly = true;
            dgvRatings.RowHeadersVisible = false;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvRatings.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvRatings.RowTemplate.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvRatings.RowTemplate.Height = 40;
            dgvRatings.Size = new Size(863, 462);
            dgvRatings.TabIndex = 4;
            dgvRatings.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvRatings.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvRatings.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvRatings.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvRatings.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvRatings.ThemeStyle.BackColor = Color.WhiteSmoke;
            dgvRatings.ThemeStyle.GridColor = Color.FromArgb(224, 224, 224);
            dgvRatings.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvRatings.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvRatings.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvRatings.ThemeStyle.HeaderStyle.ForeColor = Color.FromArgb(55, 65, 81);
            dgvRatings.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvRatings.ThemeStyle.HeaderStyle.Height = 35;
            dgvRatings.ThemeStyle.ReadOnly = true;
            dgvRatings.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvRatings.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRatings.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvRatings.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvRatings.ThemeStyle.RowsStyle.Height = 40;
            dgvRatings.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvRatings.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // colTourName
            // 
            colTourName.DataPropertyName = "TourName";
            colTourName.FillWeight = 150F;
            colTourName.HeaderText = "Tên Tour";
            colTourName.Name = "colTourName";
            colTourName.ReadOnly = true;
            // 
            // colUserName
            // 
            colUserName.DataPropertyName = "UserName";
            colUserName.FillWeight = 120F;
            colUserName.HeaderText = "Người đánh giá";
            colUserName.Name = "colUserName";
            colUserName.ReadOnly = true;
            // 
            // colRatingScore
            // 
            colRatingScore.DataPropertyName = "RatingScore";
            colRatingScore.FillWeight = 70F;
            colRatingScore.HeaderText = "Số sao";
            colRatingScore.Name = "colRatingScore";
            colRatingScore.ReadOnly = true;
            // 
            // colComment
            // 
            colComment.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colComment.DataPropertyName = "Comment";
            colComment.FillWeight = 200F;
            colComment.HeaderText = "Bình luận";
            colComment.Name = "colComment";
            colComment.ReadOnly = true;
            // 
            // colRatingDate
            // 
            colRatingDate.DataPropertyName = "RatingDate";
            colRatingDate.FillWeight = 120F;
            colRatingDate.HeaderText = "Ngày đánh giá";
            colRatingDate.Name = "colRatingDate";
            colRatingDate.ReadOnly = true;
            // 
            // guna2ControlBox1
            // 
            guna2ControlBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2ControlBox1.CustomizableEdges = customizableEdges1;
            guna2ControlBox1.FillColor = Color.Transparent;
            guna2ControlBox1.IconColor = Color.Gray;
            guna2ControlBox1.Location = new Point(877, 3);
            guna2ControlBox1.Margin = new Padding(4, 3, 4, 3);
            guna2ControlBox1.Name = "guna2ControlBox1";
            guna2ControlBox1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2ControlBox1.Size = new Size(52, 33);
            guna2ControlBox1.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(8, 145, 178);
            lblTitle.Location = new Point(29, 29);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(183, 30);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Quản lý Đánh giá";
            // 
            // frmManageRatings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(933, 577);
            Controls.Add(guna2Panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmManageRatings";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Đánh giá";
            FormClosed += frmManageRatings_FormClosed;
            Load += frmManageRatings_Load;
            guna2Panel1.ResumeLayout(false);
            guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRatings).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private Guna.UI2.WinForms.Guna2DataGridView dgvRatings;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTourName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRatingScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colComment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRatingDate;
    }
}