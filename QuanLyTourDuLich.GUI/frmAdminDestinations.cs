using QuanLyTourDuLich.BUS; // Namespace BUS
using QuanLyTourDuLich.DAL.Models; // Namespace Models
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmAdminDestinations : Form
    {
        private DestinationBUS destinationBUS;
        private BindingSource destinationBindingSource = new BindingSource();

        public frmAdminDestinations()
        {
            InitializeComponent();
            destinationBUS = new DestinationBUS(); // Khởi tạo BUS

            // Cấu hình DataGridView
            dgvDestinations.AutoGenerateColumns = false; // Tắt tự tạo cột
            dgvDestinations.DataSource = destinationBindingSource;
            SetupDataGridViewColumns(); // Gọi hàm thiết lập cột
        }

        // --- HÀM THIẾT LẬP CỘT CHO DATAGRIDVIEW ---
        private void SetupDataGridViewColumns()
        {
            dgvDestinations.Columns.Clear();

            dgvDestinations.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colID",
                DataPropertyName = "DestinationID", // Tên thuộc tính trong Destinations
                HeaderText = "ID",
                Width = 60
            });

            dgvDestinations.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colName",
                DataPropertyName = "Name",
                HeaderText = "Tên Điểm đến",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill // Tự co giãn
            });

            dgvDestinations.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDescription",
                DataPropertyName = "Description",
                HeaderText = "Mô tả",
                Width = 300
            });
            dgvDestinations.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colImageUrl",
                DataPropertyName = "ImageUrl",
                HeaderText = "Link Ảnh",
                Width = 200
            });
        }

        // --- XỬ LÝ SỰ KIỆN ---

        private void frmAdminDestinations_Load(object sender, EventArgs e)
        {
            LoadDestinations(); // Tải danh sách khi form load
        }

        // Tải danh sách (có thể nhận danh sách lọc từ tìm kiếm)
        private void LoadDestinations(List<Destinations> destinations = null)
        {
            try
            {
                var destinationList = destinations ?? destinationBUS.GetAllDestinations();
                destinationBindingSource.DataSource = destinationList;

                if (dgvDestinations.Rows.Count > 0) { dgvDestinations.ClearSelection(); }
                ClearForm(); // Xóa trắng form nhập liệu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách điểm đến: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Khi chọn một dòng, hiển thị thông tin lên form
        private void dgvDestinations_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDestinations.CurrentRow != null && dgvDestinations.CurrentRow.DataBoundItem is Destinations selectedDest)
            {
                txtName.Text = selectedDest.Name;
                txtDescription.Text = selectedDest.Description;
                txtImageUrl.Text = selectedDest.ImageUrl;
            }
        }

        // Xóa trắng các ô nhập liệu
        private void ClearForm()
        {
            txtName.Clear();
            txtDescription.Clear();
            txtImageUrl.Clear();
            dgvDestinations.ClearSelection();
            txtName.Focus();
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Sự kiện click nút "Thêm"
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out Destinations newDest)) return;
            try
            {
                if (destinationBUS.AddDestination(newDest))
                {
                    MessageBox.Show("Thêm điểm đến thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDestinations(); // Tải lại
                }
                else
                {
                    MessageBox.Show("Thêm thất bại. Tên điểm đến có thể đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm điểm đến: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện click nút "Sửa"
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvDestinations.CurrentRow == null || !(dgvDestinations.CurrentRow.DataBoundItem is Destinations selectedDest))
            {
                MessageBox.Show("Vui lòng chọn một điểm đến để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput(out Destinations updatedData)) return;

            updatedData.DestinationID = selectedDest.DestinationID; // Gán ID của điểm đến đã chọn

            try
            {
                if (destinationBUS.ModifyDestination(updatedData))
                {
                    MessageBox.Show("Cập nhật điểm đến thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDestinations(); // Tải lại
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại. Tên điểm đến mới có thể đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật điểm đến: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện click nút "Xóa"
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDestinations.CurrentRow != null && dgvDestinations.CurrentRow.DataBoundItem is Destinations selectedDest)
            {
                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa điểm đến '{selectedDest.Name}' không? \nLƯU Ý: Chỉ xóa được nếu không có Tour nào thuộc điểm đến này.",
                                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (destinationBUS.RemoveDestination(selectedDest.DestinationID))
                        {
                            MessageBox.Show("Xóa điểm đến thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDestinations(); // Tải lại
                        }
                        else
                        {
                            MessageBox.Show("Xóa thất bại. Điểm đến này có thể đang được sử dụng bởi một hoặc nhiều Tour.", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa điểm đến: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một điểm đến để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Sự kiện click nút "Tìm" (Chưa làm, có thể thêm sau nếu cần)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng tìm kiếm chưa được cài đặt.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // string keyword = txtSearch.Text.Trim();
            // try
            // {
            //     // Cần thêm hàm Search trong DestinationBUS
            //     // var searchResults = destinationBUS.SearchDestinations(keyword);
            //     // LoadDestinations(searchResults);
            //     // if (!searchResults.Any()) { MessageBox.Show("Không tìm thấy..."); }
            // }
            // catch (Exception ex) { /* ... báo lỗi ... */ }
        }

        // Sự kiện click nút "Tải lại"
        private void btnLoadAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadDestinations(); // Tải lại tất cả
        }

        // Hàm kiểm tra dữ liệu nhập vào (Validation)
        private bool ValidateInput(out Destinations destination)
        {
            destination = null;
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Tên điểm đến không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            // Tạo đối tượng Destinations nếu hợp lệ
            destination = new Destinations
            {
                Name = txtName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                ImageUrl = txtImageUrl.Text.Trim()
            };
            return true;
        }
    }
}