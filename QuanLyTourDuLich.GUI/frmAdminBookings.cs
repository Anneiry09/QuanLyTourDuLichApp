using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq; // Cần cho LINQ (Select)
using System.Windows.Forms;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmAdminBookings : Form
    {
        private BookingBUS bookingBUS;
        private BindingSource bookingBindingSource = new BindingSource();

        public frmAdminBookings()
        {
            InitializeComponent();
            bookingBUS = new BookingBUS(); // Khởi tạo BUS

            // Cấu hình DataGridView
            dgvBookings.AutoGenerateColumns = false; // Tắt tự tạo cột
            dgvBookings.DataSource = bookingBindingSource;
            SetupDataGridViewColumns(); // Gọi hàm thiết lập cột
        }

        // --- HÀM THIẾT LẬP CỘT CHO DATAGRIDVIEW ---
        private void SetupDataGridViewColumns()
        {
            dgvBookings.Columns.Clear();

            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBookingID",
                DataPropertyName = "BookingID",
                HeaderText = "ID",
                Width = 60
            });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colUser",
                DataPropertyName = "UserFullName",
                HeaderText = "Người đặt",
                Width = 150
            });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTour",
                DataPropertyName = "TourName",
                HeaderText = "Tên Tour",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBookingDate",
                DataPropertyName = "BookingDate",
                HeaderText = "Ngày đặt",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNumPeople",
                DataPropertyName = "NumberOfPeople",
                HeaderText = "Số người",
                Width = 80
            });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTotalPrice",
                DataPropertyName = "TotalPrice",
                HeaderText = "Tổng tiền",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                DataPropertyName = "Status",
                HeaderText = "Trạng thái",
                Width = 100
            });
        }

        // --- XỬ LÝ SỰ KIỆN ---

        private void frmAdminBookings_Load(object sender, EventArgs e)
        {
            LoadBookings(); // Tải danh sách khi form load
        }

        // Tải danh sách booking (có thể thêm lọc sau)
        private void LoadBookings() // Có thể thêm tham số List<Bookings> nếu có tìm kiếm
        {
            try
            {
                // Gọi BUS để lấy tất cả booking (đã Include User và Tour)
                var bookingList = bookingBUS.GetAllBookings();

                // Tạo danh sách mới để hiển thị (lấy tên thay vì ID)
                var displayList = bookingList.Select(b => new BookingDisplayModel(b)).ToList();

                bookingBindingSource.DataSource = displayList;

                if (dgvBookings.Rows.Count > 0) { dgvBookings.ClearSelection(); }
                ClearForm(); // Xóa trắng form chi tiết
                btnUpdateStatus.Enabled = false; // Tắt nút cập nhật ban đầu
                cmbStatus.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách booking: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Lớp lồng để hiển thị tên User và Tour
        public class BookingDisplayModel : Bookings
        {
            public string UserFullName { get; set; }
            public string TourName { get; set; }
            public BookingDisplayModel(Bookings b)
            {
                this.BookingID = b.BookingID;
                this.ID_user = b.ID_user;
                this.TourID = b.TourID;
                this.NumberOfPeople = b.NumberOfPeople;
                this.TotalPrice = b.TotalPrice;
                this.BookingDate = b.BookingDate;
                this.Status = b.Status;
                // Lấy tên từ object đã Include
                this.UserFullName = b.User_tour?.Full_name ?? "N/A";
                this.TourName = b.Tours?.Name ?? "N/A";
            }
        }


        // Khi chọn một dòng, hiển thị thông tin và bật controls cập nhật
        private void dgvBookings_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBookings.CurrentRow != null && dgvBookings.CurrentRow.DataBoundItem is BookingDisplayModel selectedBooking)
            {
                txtBookingID.Text = selectedBooking.BookingID.ToString();
                txtUserFullName.Text = selectedBooking.UserFullName;
                txtTourName.Text = selectedBooking.TourName;
                cmbStatus.SelectedItem = selectedBooking.Status; // Chọn trạng thái hiện tại 
                // Kiểm tra xem booking đã bị hủy chưa
                if (selectedBooking.Status == "CANCELLED")
                {
                    // Nếu đã hủy, vô hiệu hóa
                    cmbStatus.Enabled = false;
                    btnUpdateStatus.Enabled = false;
                }
                else
                {
                    // Nếu chưa hủy (NEW, CONFIRMED, PENDING_PAYMENT...), cho phép sửa
                    cmbStatus.Enabled = true;
                    btnUpdateStatus.Enabled = true;
                }
            }
            else
            {
                // Nếu không chọn dòng nào, xóa form và tắt controls
                ClearForm();
                cmbStatus.Enabled = false;
                btnUpdateStatus.Enabled = false;
            }
        }

        // Xóa trắng các ô nhập liệu (chi tiết)
        private void ClearForm()
        {
            txtBookingID.Clear();
            txtUserFullName.Clear();
            txtTourName.Clear();
            cmbStatus.SelectedIndex = -1; // Bỏ chọn trạng thái
        }

        // Sự kiện click nút "Cập nhật trạng thái"
        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvBookings.CurrentRow == null || !(dgvBookings.CurrentRow.DataBoundItem is BookingDisplayModel selectedBooking))
            {
                MessageBox.Show("Vui lòng chọn một booking để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newStatus = cmbStatus.SelectedItem?.ToString(); // Lấy trạng thái mới từ ComboBox

            if (string.IsNullOrEmpty(newStatus))
            {
                MessageBox.Show("Vui lòng chọn trạng thái mới.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Không cho cập nhật nếu trạng thái không đổi
            if (newStatus == selectedBooking.Status)
            {
                MessageBox.Show("Trạng thái không có gì thay đổi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                if (bookingBUS.UpdateBookingStatus(selectedBooking.BookingID, newStatus))
                {
                    MessageBox.Show("Cập nhật trạng thái booking thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBookings(); // Tải lại danh sách để thấy thay đổi
                }
                else
                {
                    // Lỗi này có thể xảy ra nếu BUS (lớp 2) chặn (ví dụ: hết chỗ khi CONFIRM)
                    MessageBox.Show("Cập nhật trạng thái thất bại.\nLý do: Booking đã bị hủy (không thể sửa) hoặc Tour đã hết chỗ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật trạng thái: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadBookings(List<Bookings> bookingList)
        {
            try
            {
                // Tạo danh sách mới để hiển thị (lấy tên thay vì ID)
                var displayList = bookingList.Select(b => new BookingDisplayModel(b)).ToList();

                bookingBindingSource.DataSource = displayList;

                if (dgvBookings.Rows.Count > 0) { dgvBookings.ClearSelection(); }
                ClearForm(); // Xóa trắng form chi tiết
                btnUpdateStatus.Enabled = false; // Tắt nút cập nhật ban đầu
                cmbStatus.Enabled = false;

                // Thông báo nếu tìm kiếm không ra kết quả
                if (!displayList.Any() && !string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    MessageBox.Show("Không tìm thấy booking nào khớp với từ khóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị danh sách booking: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                var searchResults = bookingBUS.SearchBookings(keyword);
                LoadBookings(searchResults); // Tải kết quả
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
            LoadBookings(); // Tải lại tất cả
        }

        private void guna2ControlBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
