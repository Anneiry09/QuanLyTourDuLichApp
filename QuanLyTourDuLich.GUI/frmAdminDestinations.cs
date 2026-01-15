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
            LoadAllDestinations(); // Tải danh sách khi form load
        }

        // Tải danh sách (có thể nhận danh sách lọc từ tìm kiếm)
        private void LoadAllDestinations(List<Destinations> destinations = null) //sửa lại 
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

        // --- HÀM MỚI (OVERLOAD) ĐỂ HIỂN THỊ DỮ LIỆU ---
        private void LoadDestinations(List<Destinations> destinations)
        {
            try
            {
                destinationBindingSource.DataSource = destinations;

                if (dgvDestinations.Rows.Count > 0) { dgvDestinations.ClearSelection(); }
                ClearForm(); // Xóa trắng form nhập liệu

                // Thông báo nếu tìm kiếm không ra kết quả
                if (!destinations.Any() && !string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    MessageBox.Show("Không tìm thấy điểm đến nào khớp với từ khóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị danh sách điểm đến: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    LoadAllDestinations(); // Tải lại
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
                    LoadAllDestinations(); // Tải lại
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
            // 1. Kiểm tra đã chọn dòng chưa
            if (dgvDestinations.CurrentRow == null || !(dgvDestinations.CurrentRow.DataBoundItem is Destinations selectedDest))
            {
                MessageBox.Show("Vui lòng chọn một điểm đến để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. (YÊU CẦU 1) Kiểm tra xem có tour nào liên kết không
                if (destinationBUS.CheckDestinationHasTours(selectedDest.DestinationID))
                {
                    // Nếu có tour -> Báo lỗi và không cho xóa
                    MessageBox.Show(
                        $"Không thể xóa điểm đến '{selectedDest.Name}'.\nLý do: Vẫn còn tour du lịch đang sử dụng điểm đến này.",
                        "Lỗi ràng buộc",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                else
                {
                    // 3. (YÊU CẦU 2) Nếu không có tour -> Hiển thị thông báo xác nhận
                    var dialogResult = MessageBox.Show(
                        $"Điểm đến '{selectedDest.Name}' không có tour nào liên kết.\nBạn có chắc chắn muốn xóa điểm đến này không?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (dialogResult == DialogResult.Yes)
                    {
                        // 4. Nếu user đồng ý -> Thực hiện xóa
                        if (destinationBUS.RemoveDestination(selectedDest.DestinationID))
                        {
                            MessageBox.Show("Xóa điểm đến thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadAllDestinations(); // Tải lại
                        }
                    }
                    // Nếu user chọn No -> không làm gì cả
                }
            }
            catch (Exception ex)
            {
                // Bắt các lỗi khác (ví dụ: lỗi CSDL, hoặc lỗi Foreign Key nếu có)
                MessageBox.Show("Lỗi khi xóa điểm đến: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện click nút "Tìm"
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
                var searchResults = destinationBUS.SearchDestinations(keyword);
                LoadDestinations(searchResults); // Tải kết quả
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
            LoadAllDestinations(); // Tải lại tất cả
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