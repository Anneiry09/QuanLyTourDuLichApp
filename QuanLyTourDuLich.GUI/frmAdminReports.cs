// --- THÊM THƯ VIỆN EPPLUS ---
using OfficeOpenXml;
using OfficeOpenXml.Style;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Quality;
using QuanLyTourDuLich.BUS;
using QuanLyTourDuLich.BUS.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics; // Cho Process.Start
using System.Drawing; // Thêm cho EPPlus Color
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmAdminReports : Form
    {
        private BookingBUS _bookingBUS;
        private List<MonthlyReportStats> _currentReportData;

        public frmAdminReports()
        {
            InitializeComponent();
            _bookingBUS = new BookingBUS();
            _currentReportData = new List<MonthlyReportStats>();

            // --- EPPLUS 8.x: KHÔNG DÙNG LicenseContext NỮA ---
            // Nếu bạn dùng cho bài tập / cá nhân / demo:
            ExcelPackage.License.SetNonCommercialPersonal("QuanLyTourDuLichApp");   // ⬅ SỬA Ở ĐÂY
            GlobalFontSettings.FontResolver = new SimpleFontResolver();

        }

        private void frmAdminReports_Load(object sender, EventArgs e)
        {
            // Cài đặt năm: 5 năm trước -> 1 năm sau
            numYear.Minimum = DateTime.Now.Year - 5;
            numYear.Maximum = DateTime.Now.Year + 1;
            numYear.Value = DateTime.Now.Year;

            // Cài đặt tháng: 0 = Cả năm, 1-12
            cmbMonth.Items.Add(new { Text = "Tất cả các tháng (Cả năm)", Value = 0 });
            for (int i = 1; i <= 12; i++)
            {
                cmbMonth.Items.Add(new { Text = $"Tháng {i}", Value = i });
            }
            cmbMonth.DisplayMember = "Text";
            cmbMonth.ValueMember = "Value";
            cmbMonth.SelectedIndex = 0; // Mặc định chọn "Cả năm"
        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            int year = (int)numYear.Value;

            dynamic selectedMonthItem = cmbMonth.SelectedItem;
            int month = (int)selectedMonthItem.Value;

            try
            {
                var allConfirmedBookings = _bookingBUS.GetConfirmedBookingsByYear(year);

                if (month > 0)
                {
                    allConfirmedBookings = allConfirmedBookings
                        .Where(b => b.BookingDate.Month == month)
                        .ToList();
                }

                decimal totalRevenue = allConfirmedBookings.Sum(b => b.TotalPrice);
                int totalBookings = allConfirmedBookings.Count();
                int totalCustomers = allConfirmedBookings.Sum(b => b.NumberOfPeople);

                lblTotalRevenue.Text = totalRevenue.ToString("N0") + " đ";
                lblTotalBookings.Text = totalBookings.ToString("N0");
                lblTotalCustomers.Text = totalCustomers.ToString("N0");

                if (month == 0)
                {
                    _currentReportData = allConfirmedBookings
                        .GroupBy(b => b.BookingDate.Month)
                        .Select(g => new MonthlyReportStats
                        {
                            Month = g.Key,
                            MonthName = $"Tháng {g.Key}",
                            TotalRevenue = g.Sum(b => b.TotalPrice),
                            TotalBookings = g.Count(),
                            TotalCustomers = g.Sum(b => b.NumberOfPeople)
                        })
                        .OrderBy(r => r.Month)
                        .ToList();
                }
                else
                {
                    _currentReportData = new List<MonthlyReportStats>
                    {
                        new MonthlyReportStats
                        {
                            Month          = month,
                            MonthName      = $"Tháng {month}",
                            TotalRevenue   = totalRevenue,
                            TotalBookings  = totalBookings,
                            TotalCustomers = totalCustomers
                        }
                    };
                }

                dgvReport.DataSource = _currentReportData;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu báo cáo: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- NÚT XUẤT EXCEL (EPPLUS 8.x) ---
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (_currentReportData == null || !_currentReportData.Any())
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var sfd = new SaveFileDialog
            {
                Filter = "Excel Workbook|*.xlsx",
                FileName = $"BaoCao_Thang{(cmbMonth.SelectedItem as dynamic).Value}_Nam{numYear.Value}.xlsx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                ExcelPackage.License.SetNonCommercialPersonal("QuanLyTourDuLichApp");

                var file = new FileInfo(sfd.FileName);
                if (file.Exists)
                {
                    // cách 1: xoá file cũ rồi tạo mới
                    file.Delete();
                    file = new FileInfo(sfd.FileName);
                }

                using (var package = new ExcelPackage(file))
                {
                    const string sheetName = "BaoCaoDoanhThu";

                    // (cách 2, nếu bạn KHÔNG muốn xoá file): xóa sheet trùng tên
                    var oldSheet = package.Workbook.Worksheets.FirstOrDefault(ws => ws.Name == sheetName);
                    if (oldSheet != null)
                        package.Workbook.Worksheets.Delete(oldSheet);

                    var ws = package.Workbook.Worksheets.Add(sheetName);

                    ws.Cells["A1:D1"].Merge = true;
                    ws.Cells["A1"].Value = $"BÁO CÁO DOANH THU NĂM {numYear.Value} - {(cmbMonth.SelectedItem as dynamic).Text}";
                    ws.Cells["A1"].Style.Font.Bold = true;
                    ws.Cells["A1"].Style.Font.Size = 16;
                    ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    ws.Cells["A3"].Value = "Tổng Doanh Thu:";
                    ws.Cells["B3"].Value = lblTotalRevenue.Text;
                    ws.Cells["A3"].Style.Font.Bold = true;

                    ws.Cells["C3"].Value = "Tổng Booking:";
                    ws.Cells["D3"].Value = lblTotalBookings.Text;
                    ws.Cells["C3"].Style.Font.Bold = true;

                    ws.Cells["A5"].Value = "Tháng";
                    ws.Cells["B5"].Value = "Doanh Thu (VND)";
                    ws.Cells["C5"].Value = "Số Booking";
                    ws.Cells["D5"].Value = "Số Khách";

                    int row = 6;
                    foreach (var x in _currentReportData)
                    {
                        ws.Cells[row, 1].Value = x.MonthName;
                        ws.Cells[row, 2].Value = x.TotalRevenue;
                        ws.Cells[row, 3].Value = x.TotalBookings;
                        ws.Cells[row, 4].Value = x.TotalCustomers;
                        row++;
                    }

                    ws.Cells[$"B6:B{row - 1}"].Style.Numberformat.Format = "#,##0";
                    ws.Cells.AutoFitColumns();

                    package.Save();
                }

                MessageBox.Show("Xuất báo cáo Excel thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Process.Start(new ProcessStartInfo
                {
                    FileName = sfd.FileName,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất file Excel: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnExportWord_Click(object sender, EventArgs e)
        {
            if (_currentReportData == null || !_currentReportData.Any())
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var sfd = new SaveFileDialog
            {
                Filter = "Word document|*.docx",
                FileName = $"BaoCao_{numYear.Value}.docx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            // mình dùng bản xuất HTML -> docx đơn giản
            var sb = new StringBuilder();
            sb.Append("<html><head><meta http-equiv='Content-Type' content='text/html; charset=UTF-8'></head><body>");
            sb.Append($"<h2 style='text-align:center'>BÁO CÁO DOANH THU TOUR</h2>");
            sb.Append($"<p>Năm: {numYear.Value} - {(cmbMonth.SelectedItem as dynamic)?.Text ?? "Tất cả các tháng"}</p>");
            sb.Append($"<p>Tổng doanh thu: {lblTotalRevenue.Text}</p>");
            sb.Append($"<p>Tổng booking: {lblTotalBookings.Text}</p>");
            sb.Append($"<p>Tổng khách: {lblTotalCustomers.Text}</p>");
            sb.Append("<table border='1' cellspacing='0' cellpadding='4'>");
            sb.Append("<tr><th>Tháng</th><th>Doanh thu (VND)</th><th>Booking</th><th>Khách</th></tr>");
            foreach (var item in _currentReportData)
            {
                sb.Append("<tr>");
                sb.Append($"<td>{item.MonthName}</td>");
                sb.Append($"<td>{item.TotalRevenue:N0}</td>");
                sb.Append($"<td>{item.TotalBookings}</td>");
                sb.Append($"<td>{item.TotalCustomers}</td>");
                sb.Append("</tr>");
            }
            sb.Append("</table></body></html>");

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

            MessageBox.Show("Xuất Word thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // ✅ QUAN TRỌNG: mở file với UseShellExecute = true
            Process.Start(new ProcessStartInfo
            {
                FileName = sfd.FileName,
                UseShellExecute = true
            });
        }



        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            if (_currentReportData == null || !_currentReportData.Any())
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "PDF file|*.pdf",
                Title = "Lưu báo cáo PDF",
                FileName = $"BaoCao_{numYear.Value}.pdf"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                // tạo pdf
                PdfDocument doc = new PdfDocument();
                var page = doc.AddPage();
                page.Size = PdfSharp.PageSize.A4;

                XGraphics gfx = XGraphics.FromPdfPage(page);

                var fontOptions = new XPdfFontOptions(PdfFontEncoding.Unicode, PdfFontEmbedding.Always);
                XFont fontTitle = new XFont("Arial", 18, XFontStyleEx.Bold, fontOptions);
                XFont fontHeader = new XFont("Arial", 11, XFontStyleEx.Bold, fontOptions);
                XFont fontBody = new XFont("Arial", 10, XFontStyleEx.Regular, fontOptions);



                // tiêu đề
                gfx.DrawString("BÁO CÁO DOANH THU TOUR", fontTitle, XBrushes.Black,
                    new XRect(0, 30, page.Width, 40), XStringFormats.TopCenter);

                // info chung
                string monthText = (cmbMonth.SelectedItem as dynamic)?.Text ?? "Tất cả các tháng";
                gfx.DrawString($"Năm: {numYear.Value} - {monthText}", fontHeader, XBrushes.Black,
                    new XPoint(40, 80));

                gfx.DrawString($"Tổng doanh thu: {lblTotalRevenue.Text}", fontHeader, XBrushes.Black,
                    new XPoint(40, 105));
                gfx.DrawString($"Tổng booking: {lblTotalBookings.Text}", fontHeader, XBrushes.Black,
                    new XPoint(40, 125));
                gfx.DrawString($"Tổng khách: {lblTotalCustomers.Text}", fontHeader, XBrushes.Black,
                    new XPoint(40, 145));

                // bảng dữ liệu
                int startY = 180;
                int rowHeight = 22;

                // header bảng
                gfx.DrawString("Tháng", fontHeader, XBrushes.Black, new XPoint(40, startY));
                gfx.DrawString("Doanh thu (VND)", fontHeader, XBrushes.Black, new XPoint(150, startY));
                gfx.DrawString("Bookings", fontHeader, XBrushes.Black, new XPoint(330, startY));
                gfx.DrawString("Khách", fontHeader, XBrushes.Black, new XPoint(420, startY));

                startY += 5;
                gfx.DrawLine(XPens.Black, 40, startY, page.Width - 40, startY);
                startY += 10;

                foreach (var item in _currentReportData)
                {
                    gfx.DrawString(item.MonthName, fontBody, XBrushes.Black, new XPoint(40, startY));
                    gfx.DrawString(string.Format("{0:N0}", item.TotalRevenue), fontBody, XBrushes.Black, new XPoint(150, startY));
                    gfx.DrawString(item.TotalBookings.ToString(), fontBody, XBrushes.Black, new XPoint(330, startY));
                    gfx.DrawString(item.TotalCustomers.ToString(), fontBody, XBrushes.Black, new XPoint(420, startY));

                    startY += rowHeight;
                }

                doc.Save(sfd.FileName);
                MessageBox.Show("Xuất PDF thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (File.Exists(sfd.FileName))
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = sfd.FileName,
                        UseShellExecute = true   // QUAN TRỌNG
                    };
                    Process.Start(psi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private class SimpleFontResolver : IFontResolver
        {
            public byte[] GetFont(string faceName)
            {
                // đổi đường dẫn nếu Windows nằm ổ khác
                if (faceName == "Arial#R")
                    return File.ReadAllBytes(@"C:\Windows\Fonts\arial.ttf");
                if (faceName == "Arial#B")
                    return File.ReadAllBytes(@"C:\Windows\Fonts\arialbd.ttf");
                return null;
            }

            public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
            {
                if (familyName.Equals("Arial", StringComparison.OrdinalIgnoreCase))
                {
                    return new FontResolverInfo(isBold ? "Arial#B" : "Arial#R");
                }

                // nếu lỡ gọi font khác thì cứ để nó tự xử lý
                return new FontResolverInfo("Arial#R");
            }
        }
    }
}