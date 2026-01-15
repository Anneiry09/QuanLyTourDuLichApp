using Guna.UI2.WinForms.Suite;

namespace QuanLyTourDuLich.GUI
{
    partial class frmAdminUsers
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            CustomizableEdges customizableEdges29 = new CustomizableEdges();
            CustomizableEdges customizableEdges30 = new CustomizableEdges();
            CustomizableEdges customizableEdges23 = new CustomizableEdges();
            CustomizableEdges customizableEdges24 = new CustomizableEdges();
            CustomizableEdges customizableEdges25 = new CustomizableEdges();
            CustomizableEdges customizableEdges26 = new CustomizableEdges();
            CustomizableEdges customizableEdges27 = new CustomizableEdges();
            CustomizableEdges customizableEdges28 = new CustomizableEdges();
            CustomizableEdges customizableEdges21 = new CustomizableEdges();
            CustomizableEdges customizableEdges22 = new CustomizableEdges();
            CustomizableEdges customizableEdges7 = new CustomizableEdges();
            CustomizableEdges customizableEdges8 = new CustomizableEdges();
            CustomizableEdges customizableEdges9 = new CustomizableEdges();
            CustomizableEdges customizableEdges10 = new CustomizableEdges();
            CustomizableEdges customizableEdges11 = new CustomizableEdges();
            CustomizableEdges customizableEdges12 = new CustomizableEdges();
            CustomizableEdges customizableEdges13 = new CustomizableEdges();
            CustomizableEdges customizableEdges14 = new CustomizableEdges();
            CustomizableEdges customizableEdges15 = new CustomizableEdges();
            CustomizableEdges customizableEdges16 = new CustomizableEdges();
            CustomizableEdges customizableEdges17 = new CustomizableEdges();
            CustomizableEdges customizableEdges18 = new CustomizableEdges();
            CustomizableEdges customizableEdges19 = new CustomizableEdges();
            CustomizableEdges customizableEdges20 = new CustomizableEdges();
            CustomizableEdges customizableEdges5 = new CustomizableEdges();
            CustomizableEdges customizableEdges6 = new CustomizableEdges();
            CustomizableEdges customizableEdges3 = new CustomizableEdges();
            CustomizableEdges customizableEdges4 = new CustomizableEdges();
            CustomizableEdges customizableEdges1 = new CustomizableEdges();
            CustomizableEdges customizableEdges2 = new CustomizableEdges();
            guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(components);
            dgvUsers = new Guna.UI2.WinForms.Guna2DataGridView();
            grpSearch = new Guna.UI2.WinForms.Guna2GroupBox();
            btnLoadAll = new Guna.UI2.WinForms.Guna2Button();
            btnSearch = new Guna.UI2.WinForms.Guna2Button();
            txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            grpDetails = new Guna.UI2.WinForms.Guna2GroupBox();
            chkIsAdmin = new Guna.UI2.WinForms.Guna2CheckBox();
            btnDelete = new Guna.UI2.WinForms.Guna2Button();
            txtPhone = new Guna.UI2.WinForms.Guna2TextBox();
            lblPhone = new Label();
            txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            lblEmail = new Label();
            txtFullName = new Guna.UI2.WinForms.Guna2TextBox();
            lblFullName = new Label();
            txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            lblUsername = new Label();
            txtUserID = new Guna.UI2.WinForms.Guna2TextBox();
            lblUserID = new Label();
            btnAdd = new Guna.UI2.WinForms.Guna2Button();
            btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            btnClearForm = new Guna.UI2.WinForms.Guna2Button();
            guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            guna2ControlBox2 = new Guna.UI2.WinForms.Guna2ControlBox();
            guna2ControlBox3 = new Guna.UI2.WinForms.Guna2ControlBox();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            grpSearch.SuspendLayout();
            grpDetails.SuspendLayout();
            SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            guna2BorderlessForm1.ContainerControl = this;
            guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dgvUsers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsers.BackgroundColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvUsers.ColumnHeadersHeight = 40;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvUsers.DefaultCellStyle = dataGridViewCellStyle3;
            dgvUsers.GridColor = Color.FromArgb(224, 224, 224);
            dgvUsers.Location = new Point(1, 115);
            dgvUsers.Margin = new Padding(4, 3, 4, 3);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowTemplate.Height = 35;
            dgvUsers.Size = new Size(1144, 387);
            dgvUsers.TabIndex = 1;
            dgvUsers.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvUsers.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvUsers.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvUsers.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvUsers.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvUsers.ThemeStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvUsers.ThemeStyle.GridColor = Color.FromArgb(224, 224, 224);
            dgvUsers.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgvUsers.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvUsers.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvUsers.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvUsers.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvUsers.ThemeStyle.HeaderStyle.Height = 40;
            dgvUsers.ThemeStyle.ReadOnly = true;
            dgvUsers.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvUsers.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvUsers.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvUsers.ThemeStyle.RowsStyle.Height = 35;
            dgvUsers.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvUsers.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;
            // 
            // grpSearch
            // 
            grpSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSearch.BorderColor = Color.Gainsboro;
            grpSearch.BorderRadius = 8;
            grpSearch.Controls.Add(btnLoadAll);
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Controls.Add(txtSearch);
            grpSearch.CustomBorderColor = Color.FromArgb(241, 245, 249);
            grpSearch.CustomizableEdges = customizableEdges29;
            grpSearch.Font = new Font("Segoe UI", 9F);
            grpSearch.ForeColor = Color.FromArgb(71, 85, 105);
            grpSearch.Location = new Point(15, 15);
            grpSearch.Margin = new Padding(4, 3, 4, 3);
            grpSearch.Name = "grpSearch";
            grpSearch.ShadowDecoration.CustomizableEdges = customizableEdges30;
            grpSearch.Size = new Size(1116, 93);
            grpSearch.TabIndex = 0;
            grpSearch.Text = "Tìm kiếm User (theo Username, Họ tên, Email)";
            // 
            // btnLoadAll
            // 
            btnLoadAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoadAll.Animated = true;
            btnLoadAll.CustomizableEdges = customizableEdges23;
            btnLoadAll.Font = new Font("Segoe UI", 9F);
            btnLoadAll.ForeColor = Color.White;
            btnLoadAll.Location = new Point(1000, 53);
            btnLoadAll.Margin = new Padding(4, 3, 4, 3);
            btnLoadAll.Name = "btnLoadAll";
            btnLoadAll.ShadowDecoration.CustomizableEdges = customizableEdges24;
            btnLoadAll.Size = new Size(103, 37);
            btnLoadAll.TabIndex = 2;
            btnLoadAll.Text = "Tải Lại";
            btnLoadAll.Click += btnLoadAll_Click;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Animated = true;
            btnSearch.BorderRadius = 6;
            btnSearch.CustomizableEdges = customizableEdges25;
            btnSearch.Font = new Font("Segoe UI", 9F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(884, 53);
            btnSearch.Margin = new Padding(4, 3, 4, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.ShadowDecoration.CustomizableEdges = customizableEdges26;
            btnSearch.Size = new Size(103, 37);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Tìm";
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Animated = true;
            txtSearch.CustomizableEdges = customizableEdges27;
            txtSearch.DefaultText = "";
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.Location = new Point(15, 50);
            txtSearch.Margin = new Padding(4, 3, 4, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập username, họ tên hoặc email... (Chức năng chưa hoạt động)";
            txtSearch.SelectedText = "";
            txtSearch.ShadowDecoration.CustomizableEdges = customizableEdges28;
            txtSearch.Size = new Size(862, 37);
            txtSearch.TabIndex = 0;
            // 
            // grpDetails
            // 
            grpDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDetails.BorderColor = Color.Gainsboro;
            grpDetails.BorderRadius = 8;
            grpDetails.Controls.Add(chkIsAdmin);
            grpDetails.Controls.Add(btnDelete);
            grpDetails.Controls.Add(txtPhone);
            grpDetails.Controls.Add(lblPhone);
            grpDetails.Controls.Add(txtEmail);
            grpDetails.Controls.Add(lblEmail);
            grpDetails.Controls.Add(txtFullName);
            grpDetails.Controls.Add(lblFullName);
            grpDetails.Controls.Add(txtUsername);
            grpDetails.Controls.Add(lblUsername);
            grpDetails.Controls.Add(txtUserID);
            grpDetails.Controls.Add(lblUserID);
            grpDetails.Controls.Add(btnAdd);
            grpDetails.Controls.Add(btnUpdate);
            grpDetails.Controls.Add(btnClearForm);
            grpDetails.CustomBorderColor = Color.FromArgb(241, 245, 249);
            grpDetails.CustomizableEdges = customizableEdges21;
            grpDetails.Font = new Font("Segoe UI", 9F);
            grpDetails.ForeColor = Color.FromArgb(71, 85, 105);
            grpDetails.Location = new Point(14, 509);
            grpDetails.Margin = new Padding(4, 3, 4, 3);
            grpDetails.Name = "grpDetails";
            grpDetails.Padding = new Padding(4, 46, 4, 3);
            grpDetails.ShadowDecoration.CustomizableEdges = customizableEdges22;
            grpDetails.Size = new Size(1118, 193);
            grpDetails.TabIndex = 2;
            grpDetails.Text = "Chi tiết User";
            // 
            // chkIsAdmin
            // 
            chkIsAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkIsAdmin.AutoSize = true;
            chkIsAdmin.BackColor = Color.Transparent;
            chkIsAdmin.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            chkIsAdmin.CheckedState.BorderRadius = 0;
            chkIsAdmin.CheckedState.BorderThickness = 0;
            chkIsAdmin.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            chkIsAdmin.CheckMarkColor = Color.DimGray;
            chkIsAdmin.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            chkIsAdmin.Location = new Point(1014, 60);
            chkIsAdmin.Margin = new Padding(4, 3, 4, 3);
            chkIsAdmin.Name = "chkIsAdmin";
            chkIsAdmin.Size = new Size(85, 19);
            chkIsAdmin.TabIndex = 8;
            chkIsAdmin.Text = " Là Admin?";
            chkIsAdmin.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            chkIsAdmin.UncheckedState.BorderRadius = 0;
            chkIsAdmin.UncheckedState.BorderThickness = 0;
            chkIsAdmin.UncheckedState.FillColor = Color.FromArgb(224, 224, 224);
            chkIsAdmin.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDelete.Animated = true;
            btnDelete.BorderRadius = 6;
            btnDelete.CustomizableEdges = customizableEdges7;
            btnDelete.Enabled = false;
            btnDelete.FillColor = Color.FromArgb(239, 68, 68);
            btnDelete.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.HoverState.FillColor = Color.FromArgb(248, 113, 113);
            btnDelete.Location = new Point(996, 145);
            btnDelete.Margin = new Padding(4, 3, 4, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnDelete.Size = new Size(103, 40);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Xóa User";
            btnDelete.Click += btnDelete_Click;
            // 
            // txtPhone
            // 
            txtPhone.Animated = true;
            txtPhone.BackColor = Color.Transparent;
            txtPhone.BorderColor = Color.Silver;
            txtPhone.BorderRadius = 6;
            txtPhone.Cursor = Cursors.IBeam;
            txtPhone.CustomizableEdges = customizableEdges9;
            txtPhone.DefaultText = "";
            txtPhone.FillColor = Color.WhiteSmoke;
            txtPhone.Font = new Font("Segoe UI", 9F);
            txtPhone.Location = new Point(691, 102);
            txtPhone.Margin = new Padding(4, 3, 4, 3);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "";
            txtPhone.SelectedText = "";
            txtPhone.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtPhone.Size = new Size(408, 42);
            txtPhone.TabIndex = 7;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.BackColor = Color.Transparent;
            lblPhone.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPhone.Location = new Point(590, 110);
            lblPhone.Margin = new Padding(4, 0, 4, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(80, 15);
            lblPhone.TabIndex = 6;
            lblPhone.Text = "Số điện thoại:";
            // 
            // txtEmail
            // 
            txtEmail.Animated = true;
            txtEmail.BackColor = Color.Transparent;
            txtEmail.BorderColor = Color.Silver;
            txtEmail.BorderRadius = 6;
            txtEmail.Cursor = Cursors.IBeam;
            txtEmail.CustomizableEdges = customizableEdges11;
            txtEmail.DefaultText = "";
            txtEmail.FillColor = Color.WhiteSmoke;
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.Location = new Point(145, 147);
            txtEmail.Margin = new Padding(4, 3, 4, 3);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "";
            txtEmail.SelectedText = "";
            txtEmail.ShadowDecoration.CustomizableEdges = customizableEdges12;
            txtEmail.Size = new Size(408, 42);
            txtEmail.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblEmail.Location = new Point(19, 155);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 15);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";
            // 
            // txtFullName
            // 
            txtFullName.Animated = true;
            txtFullName.BackColor = Color.Transparent;
            txtFullName.BorderColor = Color.Silver;
            txtFullName.BorderRadius = 6;
            txtFullName.Cursor = Cursors.IBeam;
            txtFullName.CustomizableEdges = customizableEdges13;
            txtFullName.DefaultText = "";
            txtFullName.FillColor = Color.WhiteSmoke;
            txtFullName.Font = new Font("Segoe UI", 9F);
            txtFullName.Location = new Point(145, 102);
            txtFullName.Margin = new Padding(4, 3, 4, 3);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "";
            txtFullName.SelectedText = "";
            txtFullName.ShadowDecoration.CustomizableEdges = customizableEdges14;
            txtFullName.Size = new Size(408, 42);
            txtFullName.TabIndex = 3;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.BackColor = Color.Transparent;
            lblFullName.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblFullName.Location = new Point(19, 110);
            lblFullName.Margin = new Padding(4, 0, 4, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(61, 15);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Họ và tên:";
            // 
            // txtUsername
            // 
            txtUsername.Animated = true;
            txtUsername.BackColor = Color.Transparent;
            txtUsername.BorderColor = Color.Silver;
            txtUsername.BorderRadius = 6;
            txtUsername.Cursor = Cursors.IBeam;
            txtUsername.CustomizableEdges = customizableEdges15;
            txtUsername.DefaultText = "";
            txtUsername.FillColor = Color.WhiteSmoke;
            txtUsername.Font = new Font("Segoe UI", 9F);
            txtUsername.Location = new Point(365, 57);
            txtUsername.Margin = new Padding(4, 3, 4, 3);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "";
            txtUsername.SelectedText = "";
            txtUsername.ShadowDecoration.CustomizableEdges = customizableEdges16;
            txtUsername.Size = new Size(408, 42);
            txtUsername.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.BackColor = Color.Transparent;
            lblUsername.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblUsername.Location = new Point(262, 65);
            lblUsername.Margin = new Padding(4, 0, 4, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(63, 15);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // txtUserID
            // 
            txtUserID.Animated = true;
            txtUserID.BackColor = Color.Transparent;
            txtUserID.BorderColor = Color.Silver;
            txtUserID.BorderRadius = 6;
            txtUserID.Cursor = Cursors.IBeam;
            txtUserID.CustomizableEdges = customizableEdges17;
            txtUserID.DefaultText = "";
            txtUserID.FillColor = Color.WhiteSmoke;
            txtUserID.Font = new Font("Segoe UI", 9F);
            txtUserID.Location = new Point(145, 57);
            txtUserID.Margin = new Padding(4, 3, 4, 3);
            txtUserID.Name = "txtUserID";
            txtUserID.PlaceholderText = "";
            txtUserID.ReadOnly = true;
            txtUserID.SelectedText = "";
            txtUserID.ShadowDecoration.CustomizableEdges = customizableEdges18;
            txtUserID.Size = new Size(117, 42);
            txtUserID.TabIndex = 0;
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.BackColor = Color.Transparent;
            lblUserID.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblUserID.Location = new Point(19, 65);
            lblUserID.Margin = new Padding(4, 0, 4, 0);
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(49, 15);
            lblUserID.TabIndex = 0;
            lblUserID.Text = "User ID:";
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAdd.Animated = true;
            btnAdd.BorderRadius = 6;
            btnAdd.CustomizableEdges = customizableEdges19;
            btnAdd.FillColor = Color.FromArgb(6, 182, 212);
            btnAdd.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.HoverState.FillColor = Color.FromArgb(14, 165, 233);
            btnAdd.Location = new Point(660, 145);
            btnAdd.Margin = new Padding(4, 3, 4, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.ShadowDecoration.CustomizableEdges = customizableEdges20;
            btnAdd.Size = new Size(103, 40);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Thêm mới";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUpdate.Animated = true;
            btnUpdate.BorderRadius = 6;
            btnUpdate.CustomizableEdges = customizableEdges19;
            btnUpdate.Enabled = false;
            btnUpdate.FillColor = Color.FromArgb(245, 158, 11);
            btnUpdate.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.Black;
            btnUpdate.HoverState.FillColor = Color.FromArgb(251, 191, 36);
            btnUpdate.Location = new Point(770, 145);
            btnUpdate.Margin = new Padding(4, 3, 4, 3);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.ShadowDecoration.CustomizableEdges = customizableEdges20;
            btnUpdate.Size = new Size(103, 40);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnClearForm
            // 
            btnClearForm.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClearForm.Animated = true;
            btnClearForm.BorderColor = Color.FromArgb(209, 213, 219);
            btnClearForm.BorderRadius = 6;
            btnClearForm.BorderThickness = 1;
            btnClearForm.CustomizableEdges = customizableEdges19;
            btnClearForm.FillColor = Color.WhiteSmoke;
            btnClearForm.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnClearForm.ForeColor = Color.FromArgb(55, 65, 81);
            btnClearForm.HoverState.FillColor = Color.White;
            btnClearForm.Location = new Point(880, 145);
            btnClearForm.Margin = new Padding(4, 3, 4, 3);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.ShadowDecoration.CustomizableEdges = customizableEdges20;
            btnClearForm.Size = new Size(103, 40);
            btnClearForm.TabIndex = 12;
            btnClearForm.Text = "Làm mới";
            btnClearForm.Click += btnClearForm_Click;
            // 
            // guna2ControlBox1
            // 
            guna2ControlBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2ControlBox1.CustomizableEdges = customizableEdges5;
            guna2ControlBox1.FillColor = Color.Transparent;
            guna2ControlBox1.IconColor = Color.Gray;
            guna2ControlBox1.Location = new Point(1093, 3);
            guna2ControlBox1.Margin = new Padding(4, 3, 4, 3);
            guna2ControlBox1.Name = "guna2ControlBox1";
            guna2ControlBox1.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2ControlBox1.Size = new Size(52, 33);
            guna2ControlBox1.TabIndex = 3;
            // 
            // guna2ControlBox2
            // 
            guna2ControlBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2ControlBox2.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MaximizeBox;
            guna2ControlBox2.CustomizableEdges = customizableEdges3;
            guna2ControlBox2.FillColor = Color.Transparent;
            guna2ControlBox2.IconColor = Color.Gray;
            guna2ControlBox2.Location = new Point(1033, 3);
            guna2ControlBox2.Margin = new Padding(4, 3, 4, 3);
            guna2ControlBox2.Name = "guna2ControlBox2";
            guna2ControlBox2.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2ControlBox2.Size = new Size(52, 33);
            guna2ControlBox2.TabIndex = 3;
            // 
            // guna2ControlBox3
            // 
            guna2ControlBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guna2ControlBox3.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            guna2ControlBox3.CustomizableEdges = customizableEdges1;
            guna2ControlBox3.FillColor = Color.Transparent;
            guna2ControlBox3.IconColor = Color.Gray;
            guna2ControlBox3.Location = new Point(973, 3);
            guna2ControlBox3.Margin = new Padding(4, 3, 4, 3);
            guna2ControlBox3.Name = "guna2ControlBox3";
            guna2ControlBox3.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2ControlBox3.Size = new Size(52, 33);
            guna2ControlBox3.TabIndex = 3;
            // 
            // frmAdminUsers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 251);
            ClientSize = new Size(1146, 715);
            Controls.Add(guna2ControlBox3);
            Controls.Add(guna2ControlBox2);
            Controls.Add(guna2ControlBox1);
            Controls.Add(grpDetails);
            Controls.Add(grpSearch);
            Controls.Add(dgvUsers);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            MinimumSize = new Size(933, 577);
            Name = "frmAdminUsers";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Users";
            Load += frmAdminUsers_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            grpSearch.ResumeLayout(false);
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnClearForm;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;
        private Guna.UI2.WinForms.Guna2DataGridView dgvUsers;
        private Guna.UI2.WinForms.Guna2GroupBox grpSearch;
        private Guna.UI2.WinForms.Guna2Button btnLoadAll;
        private Guna.UI2.WinForms.Guna2Button btnSearch;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2GroupBox grpDetails;
        private Guna.UI2.WinForms.Guna2TextBox txtUserID;
        private System.Windows.Forms.Label lblUserID;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private Guna.UI2.WinForms.Guna2TextBox txtPhone;
        private System.Windows.Forms.Label lblPhone;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtFullName;
        private System.Windows.Forms.Label lblFullName;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private System.Windows.Forms.Label lblUsername;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2CheckBox chkIsAdmin;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox3;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox2;
    }
}