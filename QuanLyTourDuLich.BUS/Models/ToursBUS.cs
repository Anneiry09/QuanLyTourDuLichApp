using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity; // Cần cho Include, State
using System.Linq;
using System.Text; // Cho RemoveAccents
using System.Globalization; // Cho RemoveAccents


namespace QuanLyTourDuLich.BUS
{
    // --- LỚP TIÊU CHÍ TÌM KIẾM (Đã cập nhật) ---
    public class TourSearchCriteria
    {
        public string Keyword { get; set; }
        public int? DestinationID { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinSlots { get; set; }

        // --- Thuộc tính mới cho Admin Filter ---
        public bool? IsActive { get; set; } // true = chỉ lấy active, null = lấy tất cả
        public bool HidePastTours { get; set; } // true = chỉ lấy tour tương lai
    }
    // ------------------------------------

    public class TourBUS
    {
        private DbConnection db = new DbConnection();

        // --- HÀM 1: DÙNG CHO ADMIN (Lấy tất cả, không lọc) ---
        public List<Tours> GetAllTours()
        {
            // Lấy kèm thông tin điểm đến
            return db.Tours.Include(t => t.Destinations)
                           .OrderByDescending(t => t.StartDate)
                           .ToList();
        }

        // --- *** HÀM MỚI 1: DÙNG CHO KHÁCH HÀNG (Lọc ngày VÀ trạng thái) *** ---
        public List<Tours> GetAvailableCustomerTours()
        {
            return db.Tours.Include(t => t.Destinations)
                           // *** SỬA LẠI: Thêm && t.IsActive == true ***
                           .Where(t => t.StartDate >= DateTime.Today && t.IsActive == true)
                           .OrderBy(t => t.StartDate) // Sắp xếp theo ngày gần nhất
                           .ToList();
        }

        public Tours GetTourById(int tourId)
        {
            // Lấy kèm điểm đến
            return db.Tours.Include(t => t.Destinations)
                           .FirstOrDefault(t => t.TourID == tourId);
        }

        // --- HÀM 2: DÙNG CHO ADMIN (Tìm tất cả, có lọc chi tiết) ---
        public List<Tours> SearchTours(TourSearchCriteria criteria)
        {
            var query = db.Tours.Include(t => t.Destinations).AsQueryable();

            // 1. Lọc trên SQL (hiệu quả)

            // --- BỘ LỌC MỚI CHO ADMIN ---
            if (criteria.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == criteria.IsActive.Value);
            }
            if (criteria.HidePastTours)
            {
                query = query.Where(t => t.StartDate >= DateTime.Today);
            }
            // ---------------------------

            if (criteria.DestinationID.HasValue && criteria.DestinationID.Value > 0)
            {
                query = query.Where(t => t.DestinationID == criteria.DestinationID.Value);
            }
            if (criteria.MinPrice.HasValue)
            {
                query = query.Where(t => t.BasePrice >= criteria.MinPrice.Value);
            }
            if (criteria.MaxPrice.HasValue && criteria.MaxPrice.Value > 0)
            {
                query = query.Where(t => t.BasePrice <= criteria.MaxPrice.Value);
            }
            if (criteria.MinSlots.HasValue && criteria.MinSlots.Value > 0)
            {
                query = query.Where(t => t.AvailableSlots >= criteria.MinSlots.Value);
            }

            // 2. Tải danh sách đã lọc (bằng SQL) về C#
            var sqlFilteredTours = query.ToList();

            // 3. Lọc bằng C# (cho từ khóa không dấu)
            if (!string.IsNullOrWhiteSpace(criteria.Keyword))
            {
                var searchTermUnaccentedLower = RemoveAccents(criteria.Keyword).ToLower();
                sqlFilteredTours = sqlFilteredTours.Where(t =>
                        RemoveAccents(t.Name ?? "").ToLower().Contains(searchTermUnaccentedLower) ||
                        RemoveAccents(t.Destinations?.Name ?? "").ToLower().Contains(searchTermUnaccentedLower)
                    ).ToList();
            }

            return sqlFilteredTours.OrderByDescending(t => t.StartDate).ToList(); // Sắp xếp lại theo ngày
        }

        // --- *** HÀM MỚI 2: DÙNG CHO KHÁCH HÀNG (Tìm tour CÒN BÁN & CHƯA ĐI) *** ---
        public List<Tours> SearchAvailableCustomerTours(TourSearchCriteria criteria)
        {
            var query = db.Tours.Include(t => t.Destinations).AsQueryable();

            // *** SỬA LẠI: Thêm && t.IsActive == true ***
            query = query.Where(t => t.StartDate >= DateTime.Today && t.IsActive == true);
            // ----------------------------------------

            // 1. Lọc trên SQL (hiệu quả)
            if (criteria.DestinationID.HasValue && criteria.DestinationID.Value > 0)
            {
                query = query.Where(t => t.DestinationID == criteria.DestinationID.Value);
            }
            if (criteria.MinPrice.HasValue)
            {
                query = query.Where(t => t.BasePrice >= criteria.MinPrice.Value);
            }
            if (criteria.MaxPrice.HasValue && criteria.MaxPrice.Value > 0)
            {
                query = query.Where(t => t.BasePrice <= criteria.MaxPrice.Value);
            }
            if (criteria.MinSlots.HasValue && criteria.MinSlots.Value > 0)
            {
                query = query.Where(t => t.AvailableSlots >= criteria.MinSlots.Value);
            }

            // 2. Tải danh sách đã lọc (bằng SQL) về C#
            var sqlFilteredTours = query.ToList();

            // 3. Lọc bằng C# (cho từ khóa không dấu)
            if (!string.IsNullOrWhiteSpace(criteria.Keyword))
            {
                var searchTermUnaccentedLower = RemoveAccents(criteria.Keyword).ToLower();
                sqlFilteredTours = sqlFilteredTours.Where(t =>
                        RemoveAccents(t.Name ?? "").ToLower().Contains(searchTermUnaccentedLower) ||
                        RemoveAccents(t.Destinations?.Name ?? "").ToLower().Contains(searchTermUnaccentedLower)
                    ).ToList();
            }

            return sqlFilteredTours.OrderBy(t => t.BasePrice).ToList();
        }


        public bool AddTour(Tours tour)
        {
            if (tour == null || string.IsNullOrWhiteSpace(tour.Name) || tour.BasePrice <= 0 ||
                tour.DurationDays <= 0 || tour.DestinationID <= 0) // Kiểm tra khóa ngoại
            {
                return false; // Dữ liệu không hợp lệ
            }

            try
            {
                // IsActive sẽ được tự động gán là true (1) bởi Default Value trong CSDL
                db.Tours.Add(tour);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi thêm tour: " + ex.Message);
                return false;
            }
        }

        public bool ModifyTour(Tours tour)
        {
            if (tour == null || tour.TourID <= 0 || // Cần ID để sửa
                string.IsNullOrWhiteSpace(tour.Name) || tour.BasePrice <= 0 ||
                tour.DurationDays <= 0 || tour.DestinationID <= 0)
            {
                return false; // Dữ liệu không hợp lệ
            }

            try
            {
                var existingTour = db.Tours.Find(tour.TourID);
                if (existingTour == null) return false; // Không tìm thấy tour để sửa

                // Cập nhật các thuộc tính (cách đơn giản)
                db.Entry(existingTour).CurrentValues.SetValues(tour);

                // Đảm bảo IsActive được cập nhật đúng
                existingTour.IsActive = tour.IsActive;


                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi sửa tour: " + ex.Message);
                return false;
            }
        }

        // --- HÀM MỚI: ĐỔI TRẠNG THÁI (XÓA MỀM) ---
        public bool ToggleTourStatus(int tourId)
        {
            try
            {
                var tour = db.Tours.Find(tourId);
                if (tour == null) return false;

                // Đảo ngược trạng thái
                tour.IsActive = !tour.IsActive;
                db.Entry(tour).State = EntityState.Modified;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi đổi trạng thái tour: " + ex.Message);
                return false;
            }
        }

        // Hàm bỏ dấu (giữ nguyên như trước)
        private static string RemoveAccents(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;
            text = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        public void Dispose()
        {
            db.Dispose();
        }
    }
}

