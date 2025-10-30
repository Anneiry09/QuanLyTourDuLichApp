using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmAdminUsers : Form
    {
        private UserBUS userBUS;
        private BindingSource userBindingSource = new BindingSource();

        public frmAdminUsers()
        {
            InitializeComponent();
            userBUS = new UserBUS(); // Khởi tạo BUS

            // Cấu hình DataGridView
            dgvUsers.AutoGenerateColumns = false; // Tắt tự tạo cột
            dgvUsers.DataSource = userBindingSource;
            SetupDataGridViewColumns(); // Gọi hàm thiết lập cột
        }

        // --- HÀM THIẾT LẬP CỘT CHO DATAGRIDVIEW ---
        private void SetupDataGridViewColumns()
        {
            dgvUsers.Columns.Clear();

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colID",
                DataPropertyName = "ID_user",
                HeaderText = "ID",
                Width = 80
            });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colUsername",
                DataPropertyName = "Username",
                HeaderText = "Username",
                Width = 120
            });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colFullName",
                DataPropertyName = "Full_name",
                HeaderText = "Họ tên",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colEmail",
                DataPropertyName = "Email",
                HeaderText = "Email",
                Width = 200
            });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPhone",
                DataPropertyName = "Phone",
                HeaderText = "SĐT",
                Width = 100
            });
            // Thêm cột CheckBox cho IsAdmin
            dgvUsers.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colIsAdmin",
                DataPropertyName = "IsAdmin",
                HeaderText = "Admin?",
                Width = 70
            });

        }

        // --- XỬ LÝ SỰ KIỆN ---

        private void frmAdminUsers_Load(object sender, EventArgs e)
        {
            LoadUsers(); // Tải danh sách khi form load
        }

        // Tải danh sách user
        private void LoadUsers() // Có thể thêm List<User_tour> users nếu có tìm kiếm
        {
            try
            {
                var userList = userBUS.GetAllUsers(); // Gọi BUS
                userBindingSource.DataSource = userList;

                if (dgvUsers.Rows.Count > 0) { dgvUsers.ClearSelection(); }
                ClearForm(); // Xóa trắng form chi tiết
                btnDelete.Enabled = false; // Tắt nút xóa ban đầu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách người dùng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Khi chọn một dòng, hiển thị thông tin chi tiết
        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null && dgvUsers.CurrentRow.DataBoundItem is User_tour selectedUser)
            {
                txtUserID.Text = selectedUser.ID_user;
                txtUsername.Text = selectedUser.Username;
                txtFullName.Text = selectedUser.Full_name;
                txtEmail.Text = selectedUser.Email;
                txtPhone.Text = selectedUser.Phone?.ToString() ?? string.Empty;
                chkIsAdmin.Checked = selectedUser.IsAdmin; // Hiển thị trạng thái Admin

                btnDelete.Enabled = true; // Bật nút xóa khi chọn user
            }
            else
            {
                ClearForm();
                btnDelete.Enabled = false; // Tắt nút xóa
            }
        }

        // Xóa trắng các ô chi tiết
        private void ClearForm()
        {
            txtUserID.Clear();
            txtUsername.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            chkIsAdmin.Checked = false; // Bỏ check
        }


        // Sự kiện click nút "Xóa User"
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null && dgvUsers.CurrentRow.DataBoundItem is User_tour selectedUser)
            {
                // Thêm kiểm tra không cho xóa chính mình (nếu cần)
                // if (selectedUser.ID_user == _adminLoggedInId) { ... return; }

                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa người dùng '{selectedUser.Username}' ({selectedUser.Full_name}) không? \nHành động này không thể hoàn tác!",
                                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        if (userBUS.DeleteUser(selectedUser.ID_user))
                        {
                            MessageBox.Show("Xóa người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadUsers(); // Tải lại
                        }
                        // BUS sẽ ném Exception nếu có lỗi (vd: ràng buộc booking)
                    }
                    catch (InvalidOperationException ioEx) // Bắt lỗi nghiệp vụ cụ thể (vd: còn booking)
                    {
                        MessageBox.Show($"Xóa thất bại: {ioEx.Message}", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    catch (Exception ex) // Bắt các lỗi khác
                    {
                        MessageBox.Show("Lỗi khi xóa người dùng: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một người dùng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Sự kiện click nút "Tìm" (Chưa làm)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng tìm kiếm chưa được cài đặt.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Sự kiện click nút "Tải lại"
        private void btnLoadAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadUsers(); // Tải lại tất cả
        }

    }
}