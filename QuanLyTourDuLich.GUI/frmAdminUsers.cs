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
            LoadAllUsers(); // Tải danh sách khi form load
        }

        // Tải danh sách user
        private void LoadAllUsers()
        {
            try
            {
                var userList = userBUS.GetAllUsers(); // Gọi BUS
                LoadUsers(userList); // Gọi hàm overload
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách người dùng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUsers(List<User_tour> userList)
        {
            try
            {
                userBindingSource.DataSource = userList;

                if (dgvUsers.Rows.Count > 0) { dgvUsers.ClearSelection(); }
                ClearForm(); // Xóa trắng form chi tiết
                btnDelete.Enabled = false; // Tắt nút xóa ban đầu

                // Thông báo nếu tìm kiếm không ra kết quả
                if (!userList.Any() && !string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    MessageBox.Show("Không tìm thấy người dùng nào khớp với từ khóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị danh sách người dùng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                txtUsername.ReadOnly = true; // Không cho phép sửa Username
                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
                btnDelete.Enabled = true; // Bật nút xóa khi chọn user
            }
            else
            {
                ClearForm(); // Tắt nút xóa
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

            txtUsername.ReadOnly = false; // Cho phép nhập Username khi thêm mới
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            dgvUsers.ClearSelection();
            txtUsername.Focus();
        }

        private bool ValidateInput(out User_tour user, bool isAdding = false)
        {
            user = null;
            List<string> errors = new List<string>();

            // Lấy dữ liệu
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phoneStr = txtPhone.Text.Trim();
            int? phone = null;

            // Kiểm tra
            if (isAdding && string.IsNullOrWhiteSpace(username))
            {
                errors.Add("Tên đăng nhập không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(fullName))
            {
                errors.Add("Họ và tên không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(email)) // || !userBUS.IsValidEmail(email))
            {
                errors.Add("Email không hợp lệ.");
            }
            if (!string.IsNullOrEmpty(phoneStr))
            {
                if (int.TryParse(phoneStr, out int p))
                {
                    phone = p;
                }
                else
                {
                    errors.Add("Số điện thoại phải là dạng số.");
                }
            }

            if (errors.Any())
            {
                MessageBox.Show("Vui lòng kiểm tra lại thông tin:\n- " + string.Join("\n- ", errors),
                                "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Gán dữ liệu
            user = new User_tour
            {
                ID_user = txtUserID.Text.Trim(), // Sẽ bị bỏ qua khi Add
                Username = username,
                Full_name = fullName,
                Email = email,
                Phone = phone,
                IsAdmin = chkIsAdmin.Checked
            };
            return true;
        }


        // --- CÁC SỰ KIỆN NÚT MỚI ---

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out User_tour newUser, isAdding: true))
            {
                return;
            }

            // Lấy mật khẩu mặc định (ví dụ: 123456)
            string defaultPassword = "123456"; // Hoặc có thể hiện 1 InputBox yêu cầu admin nhập
            if (MessageBox.Show($"Bạn có chắc chắn muốn tạo user '{newUser.Username}' với mật khẩu mặc định là '{defaultPassword}' không?",
                                "Xác nhận tạo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                var createdUser = userBUS.AdminCreateUser(newUser, defaultPassword);
                if (createdUser != null)
                {
                    MessageBox.Show("Tạo user thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllUsers(); // Tải lại danh sách
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tạo user thất bại:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return; // Đã được kiểm tra bởi btnUpdate.Enabled

            if (!ValidateInput(out User_tour updatedUser, isAdding: false))
            {
                return;
            }

            try
            {
                bool success = userBUS.AdminUpdateUser(updatedUser);
                if (success)
                {
                    MessageBox.Show("Cập nhật user thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllUsers(); // Tải lại danh sách
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cập nhật user thất bại:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện click nút "Xóa User"
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null && dgvUsers.CurrentRow.DataBoundItem is User_tour selectedUser)
            {
                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa người dùng '{selectedUser.Username}' ({selectedUser.Full_name}) không? \nHành động này không thể hoàn tác!",
                                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        if (userBUS.DeleteUser(selectedUser.ID_user))
                        {
                            MessageBox.Show("Xóa người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadAllUsers(); // Tải lại
                        }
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
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa để tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var searchResults = userBUS.SearchUsers(keyword);
                LoadUsers(searchResults); // Tải kết quả
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện click nút "Tải lại"
        private void btnLoadAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadAllUsers(); // Tải lại tất cả
        }

    }
}