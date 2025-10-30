using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity; // Cần cho Include, State
using System.Linq;
using System.Text; // Cho RemoveAccents
using System.Globalization; // Cho RemoveAccents


namespace QuanLyTourDuLich.BUS
{
    public class TourBUS
    {
        private DbConnection db = new DbConnection();

        public List<Tours> GetAllTours()
        {
            // Lấy kèm thông tin điểm đến
            return db.Tours.Include(t => t.Destinations)
                           .OrderByDescending(t => t.StartDate) // Sắp xếp theo ngày mới nhất
                           .ToList();
        }

        public Tours GetTourById(int tourId)
        {
            // Lấy kèm điểm đến
            return db.Tours.Include(t => t.Destinations)
                           .FirstOrDefault(t => t.TourID == tourId);
        }

        public List<Tours> SearchTours(string keyword)
        {
            var searchTermUnaccentedLower = RemoveAccents(keyword ?? "").ToLower();

            var query = db.Tours.Include(t => t.Destinations).AsQueryable(); // Bắt đầu với IQueryable

            if (!string.IsNullOrEmpty(searchTermUnaccentedLower))
            {
                // Lọc bằng cách chuyển cả dữ liệu DB về chữ thường, bỏ dấu rồi so sánh Contains
                // LƯU Ý: Cách lọc này có thể chậm với DB lớn vì hàm RemoveAccents chạy ở C#
                // Nên cân nhắc thêm cột không dấu vào DB để tối ưu
                query = query.ToList() // Tải dữ liệu về bộ nhớ để lọc bằng C#
                             .Where(t =>
                                   RemoveAccents(t.Name ?? "").ToLower().Contains(searchTermUnaccentedLower) ||
                                   RemoveAccents(t.Destinations?.Name ?? "").ToLower().Contains(searchTermUnaccentedLower)
                              ).AsQueryable(); // Chuyển lại IQueryable nếu cần
            }

            return query.OrderBy(t => t.BasePrice).ToList();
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

                // Hoặc gán từng thuộc tính nếu muốn kiểm soát chặt hơn
                // existingTour.Name = tour.Name;
                // existingTour.BasePrice = tour.BasePrice; ...

                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi sửa tour: " + ex.Message);
                return false;
            }
        }

        public bool RemoveTour(int tourId)
        {
            if (tourId <= 0) return false;

            try
            {
                var tour = db.Tours.Find(tourId);
                if (tour == null) return false;

                // Cần kiểm tra xem tour có đang được tham chiếu không (ví dụ: trong Bookings)
                // Nếu có ràng buộc khóa ngoại và có booking, lệnh Remove sẽ báo lỗi
                // if (db.Bookings.Any(b => b.TourID == tourId)) { return false; /* Hoặc throw lỗi */ }

                db.Tours.Remove(tour);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex) // Bắt lỗi khóa ngoại nếu có
            {
                Console.WriteLine("Lỗi xóa tour: " + ex.Message);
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