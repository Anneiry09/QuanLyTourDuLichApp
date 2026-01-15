using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmAdminTours : Form
    {
        private TourBUS tourBUS;
        private DestinationBUS destinationBUS;
        private BindingSource tourBindingSource = new BindingSource();

        public frmAdminTours()
        {
            InitializeComponent();
            tourBUS = new TourBUS();
            destinationBUS = new DestinationBUS();

            dgvTours.AutoGenerateColumns = false;
            dgvTours.DataSource = tourBindingSource;
            SetupDataGridViewColumns();

            cmbDestination.DisplayMember = "Name";
            cmbDestination.ValueMember = "DestinationID";
        }

        private void SetupDataGridViewColumns()
        {
            dgvTours.Columns.Clear();
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTourID", DataPropertyName = "TourID", HeaderText = "ID", Width = 60 });
            // --- *** THÊM CỘT CHECKBOX MỚI *** ---
            dgvTours.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colIsActive",
                DataPropertyName = "IsActive",
                HeaderText = "Đang bán?",
                Width = 80
            });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTourName", DataPropertyName = "Name", HeaderText = "Tên Tour", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDestination", DataPropertyName = "DestinationName", HeaderText = "Điểm đến", Width = 150 });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrice", DataPropertyName = "BasePrice", HeaderText = "Giá", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStartDate", DataPropertyName = "StartDate", HeaderText = "Ngày đi", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDuration", DataPropertyName = "DurationDays", HeaderText = "Số ngày", Width = 80 });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSlots", DataPropertyName = "AvailableSlots", HeaderText = "Số chỗ", Width = 80 });
        }

        private void frmAdminTours_Load(object sender, EventArgs e)
        {
            LoadDestinations();

            chkFilterActive.Checked = true;
            chkFilterUpcoming.Checked = true;

            RefreshTourData();
        }

        private void LoadDestinations()
        {
            try
            {
                var destinations = destinationBUS.GetAllDestinations();
                cmbDestination.DataSource = destinations;
                cmbDestination.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh sách điểm đến: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void LoadTours(List<Tours> tours)
        {
            try
            {
                var displayList = (tours ?? new List<Tours>()).Select(t => new TourDisplayModel(t)).ToList();
                tourBindingSource.DataSource = displayList;

                if (dgvTours.Rows.Count > 0) { dgvTours.ClearSelection(); }
                ClearForm(); ;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh sách tour: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        // --- *** HÀM MỚI: TẬP TRUNG LOGIC TÌM KIẾM/LỌC *** ---
        private void RefreshTourData()
        {
            try
            {
                // 1. Thu thập tất cả tiêu chí
                var criteria = new TourSearchCriteria
                {
                    Keyword = txtSearch.Text.Trim(),

                    // Nếu CheckBox được chọn, gán giá trị; nếu không, gán null (lấy tất cả)
                    IsActive = chkFilterActive.Checked ? (bool?)true : null,

                    // Nếu CheckBox được chọn, gán true; nếu không, gán false
                    HidePastTours = chkFilterUpcoming.Checked
                };

                // 2. Gọi BUS
                var tourList = tourBUS.SearchTours(criteria);

                // 3. Hiển thị
                LoadTours(tourList); // Gọi hàm hiển thị
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tour: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadTours(new List<Tours>());
            }
        }
        public class TourDisplayModel : Tours
        {
            public string DestinationName { get; set; }
            public TourDisplayModel(Tours tour)
            {
                this.TourID = tour.TourID; this.Name = tour.Name; this.Description = tour.Description; this.BasePrice = tour.BasePrice; this.StartDate = tour.StartDate; this.DurationDays = tour.DurationDays; this.DeparturePoint = tour.DeparturePoint; this.AvailableSlots = tour.AvailableSlots; this.ImageUrl = tour.ImageUrl; this.DestinationID = tour.DestinationID;
                // *** THÊM DÒNG NÀY ***
                this.IsActive = tour.IsActive;
                // Quan trọng: Gán Destinations để có thể truy cập Name
                this.Destinations = tour.Destinations;
                this.DestinationName = tour.Destinations?.Name ?? "N/A";
            }
        }


        private void dgvTours_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTours.CurrentRow != null && dgvTours.CurrentRow.DataBoundItem is TourDisplayModel selectedTour)
            {
                txtTourName.Text = selectedTour.Name;
                txtPrice.Text = selectedTour.BasePrice.ToString("F0");
                dtpStartDate.Value = selectedTour.StartDate > dtpStartDate.MinDate && selectedTour.StartDate < dtpStartDate.MaxDate ? selectedTour.StartDate : DateTime.Today;
                cmbDestination.SelectedValue = selectedTour.DestinationID;
                txtImageUrl.Text = selectedTour.ImageUrl;
                numDuration.Value = Math.Max(numDuration.Minimum, Math.Min(numDuration.Maximum, selectedTour.DurationDays));
                numSlots.Value = Math.Max(numSlots.Minimum, Math.Min(numSlots.Maximum, selectedTour.AvailableSlots));
                txtDeparturePoint.Text = selectedTour.DeparturePoint;
                txtDescription.Text = selectedTour.Description;
                chkIsActiveDetail.Checked = selectedTour.IsActive;
                // Cập nhật trạng thái nút btnToggleStatus
                btnToggleStatus.Enabled = true;
                if (selectedTour.IsActive)
                {
                    btnToggleStatus.Text = "Ngưng Bán";
                    btnToggleStatus.FillColor = Color.FromArgb(239, 68, 68); // Màu Đỏ
                    btnToggleStatus.HoverState.FillColor = Color.FromArgb(248, 113, 113);
                }
                else
                {
                    btnToggleStatus.Text = "Kích Hoạt Lại";
                    btnToggleStatus.FillColor = Color.FromArgb(34, 197, 94); // Màu Xanh lá
                    btnToggleStatus.HoverState.FillColor = Color.FromArgb(74, 222, 128);
                }
            }
            else
            {
                ClearForm(); // Sẽ tự động vô hiệu hóa nút
            }
        }

        private void ClearForm()
        {
            txtTourName.Clear(); txtPrice.Clear(); dtpStartDate.Value = DateTime.Today; cmbDestination.SelectedIndex = -1; txtImageUrl.Clear(); numDuration.Value = numDuration.Minimum > 0 ? numDuration.Minimum : 1; numSlots.Value = numSlots.Minimum >= 0 ? numSlots.Minimum : 0; txtDeparturePoint.Clear(); txtDescription.Clear();
            if (dgvTours.CurrentRow != null) dgvTours.ClearSelection();
            chkIsActiveDetail.Checked = true;
            btnToggleStatus.Enabled = false;
            btnToggleStatus.Text = "Đổi Trạng Thái";
            btnToggleStatus.FillColor = Color.FromArgb(100, 116, 139); // Màu Xám
            btnToggleStatus.HoverState.FillColor = Color.FromArgb(148, 163, 184);
            txtTourName.Focus();
        }

        private void btnClearForm_Click(object sender, EventArgs e) { ClearForm(); }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateTourInput(out Tours newTour)) return;
            try
            {
                if (tourBUS.AddTour(newTour))
                {
                    MessageBox.Show("Thêm tour thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // *** SỬA LỖI: Gọi RefreshTourData() thay vì LoadTours() ***
                    RefreshTourData();

                    // --- GỌI REFRESH frmMain ---
                    frmMain mainForm = Application.OpenForms.OfType<frmMain>().FirstOrDefault();
                    if (mainForm != null && !mainForm.IsDisposed) { mainForm.RefreshTours(); }
                }
                else { MessageBox.Show("Thêm tour thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi thêm tour: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvTours.CurrentRow == null || !(dgvTours.CurrentRow.DataBoundItem is TourDisplayModel selectedTourDisplay)) { MessageBox.Show("Vui lòng chọn một tour để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!ValidateTourInput(out Tours updatedTourData)) return;
            updatedTourData.TourID = selectedTourDisplay.TourID;
            updatedTourData.IsActive = chkIsActiveDetail.Checked;
            try
            {
                if (tourBUS.ModifyTour(updatedTourData))
                {
                    MessageBox.Show("Cập nhật tour thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshTourData();

                    // --- GỌI REFRESH frmMain ---
                    frmMain mainForm = Application.OpenForms.OfType<frmMain>().FirstOrDefault();
                    if (mainForm != null && !mainForm.IsDisposed) { mainForm.RefreshTours(); }
                }
                else { MessageBox.Show("Cập nhật tour thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi cập nhật tour: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnToggleStatus_Click(object sender, EventArgs e)
        {
            if (dgvTours.CurrentRow != null && dgvTours.CurrentRow.DataBoundItem is TourDisplayModel selectedTour)
            {
                string actionText = selectedTour.IsActive ? "NGƯNG BÁN" : "KÍCH HOẠT LẠI";

                if (MessageBox.Show($"Bạn có chắc chắn muốn {actionText} tour '{selectedTour.Name}' không?",
                                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (tourBUS.ToggleTourStatus(selectedTour.TourID))
                        {
                            MessageBox.Show($"Đã {actionText} tour thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            RefreshTourData();

                            // Refresh lại frmMain nếu nó đang mở
                            frmMain mainForm = Application.OpenForms.OfType<frmMain>().FirstOrDefault();
                            if (mainForm != null && !mainForm.IsDisposed) { mainForm.RefreshTours(); }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi đổi trạng thái tour: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một tour để đổi trạng thái.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            RefreshTourData(); // Chỉ cần gọi hàm Refresh
        }
        private void btnLoadAll_Click(object sender, EventArgs e)
        {
            // Xóa bộ lọc
            txtSearch.Clear();
            chkFilterActive.Checked = false; // Bỏ check
            chkFilterUpcoming.Checked = false; // Bỏ check

            RefreshTourData(); // Tải lại với bộ lọc rỗng
        }
        private void FilterCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            RefreshTourData(); // Tải lại dữ liệu mỗi khi CheckBox thay đổi
        }
        // Sự kiện mới cho 2 CheckBox
        private bool ValidateTourInput(out Tours tour)
        {
            tour = null;
            List<string> errors = new List<string>();
            if (string.IsNullOrWhiteSpace(txtTourName.Text)) errors.Add("Tên tour không được để trống.");
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0) errors.Add("Giá tour phải là số dương.");
            if (cmbDestination.SelectedValue == null || !(cmbDestination.SelectedValue is int) || (int)cmbDestination.SelectedValue <= 0) errors.Add("Vui lòng chọn điểm đến.");
            // Bỏ kiểm tra ngày quá khứ để cho phép sửa tour cũ
            // if (dtpStartDate.Value.Date < DateTime.Today) errors.Add("Ngày khởi hành không thể là ngày trong quá khứ.");
            if (numDuration.Value <= 0) errors.Add("Thời lượng tour phải lớn hơn 0.");
            if (numSlots.Value < 0) errors.Add("Số chỗ không thể là số âm.");
            if (string.IsNullOrWhiteSpace(txtDeparturePoint.Text)) errors.Add("Điểm khởi hành không được để trống.");
            if (errors.Any()) { MessageBox.Show("Vui lòng kiểm tra lại thông tin:\n- " + string.Join("\n- ", errors), "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            tour = new Tours
            {
                Name = txtTourName.Text.Trim(),
                BasePrice = price,
                DestinationID = (int)cmbDestination.SelectedValue,
                StartDate = dtpStartDate.Value.Date,
                DurationDays = (int)numDuration.Value,
                AvailableSlots = (int)numSlots.Value,
                DeparturePoint = txtDeparturePoint.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                ImageUrl = txtImageUrl.Text.Trim(),
                IsActive = chkIsActiveDetail.Checked
            };
            if (dgvTours.CurrentRow != null && dgvTours.CurrentRow.DataBoundItem is TourDisplayModel selectedTour)
            {
                tour.IsActive = selectedTour.IsActive; // Giữ nguyên trạng thái active khi "Sửa"
            }
            else
            {
                tour.IsActive = true; // Mặc định khi "Thêm"
            }

            return true;
        }
        private void guna2ControlBox1_Click(object sender, EventArgs e) { this.Close(); }

        private void grpTourDetails_Click(object sender, EventArgs e)
        {

        }
    }
}