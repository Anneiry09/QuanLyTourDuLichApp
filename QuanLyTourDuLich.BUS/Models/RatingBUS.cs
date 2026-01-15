using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace QuanLyTourDuLich.BUS
{
    // --- LỚP VIEWMODEL NÊN ĐẶT BÊN NGOÀI ---
    // (Vẫn thuộc namespace BUS, nhưng không nằm trong lớp RatingBUS)
    public class RatingAdminViewModel
    {
        public int RatingID { get; set; }
        public string TourName { get; set; }
        public string UserName { get; set; }
        public int RatingScore { get; set; }
        public string Comment { get; set; }
        public DateTime RatingDate { get; set; }
    }

    // Lớp BUS nên implement IDisposable để báo hiệu rằng nó cần được dọn dẹp
    public class RatingBUS : IDisposable
    {
        // --- CHỈ DÙNG MỘT DbContext ---
        private DbConnection _context;

        public RatingBUS()
        {
            _context = new DbConnection();
        }

        /// <summary>
        /// Thêm một đánh giá mới và cập nhật trạng thái "IsRated" của Booking
        /// </summary>
        public bool AddRating(Ratings newRating)
        {
            if (newRating == null || newRating.BookingID <= 0 || newRating.RatingScore < 1 || newRating.RatingScore > 5)
            {
                throw new ArgumentException("Thông tin đánh giá không hợp lệ.");
            }

            try
            {
                // 1. Tìm booking tương ứng
                // --- SỬA LẠI: Dùng _context ---
                var booking = _context.Bookings.Find(newRating.BookingID);
                if (booking == null)
                {
                    throw new InvalidOperationException("Không tìm thấy booking để đánh giá.");
                }

                // 2. Kiểm tra xem đã đánh giá chưa
                if (booking.IsRated)
                {
                    throw new InvalidOperationException("Booking này đã được đánh giá trước đó.");
                }

                // 3. Cập nhật booking
                booking.IsRated = true;
                _context.Entry(booking).State = EntityState.Modified;

                // 4. Thêm đánh giá mới
                newRating.RatingDate = DateTime.Now;
                _context.Ratings.Add(newRating);

                // 5. Lưu tất cả thay đổi
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi thêm đánh giá: " + ex.Message);
                throw; // Ném lỗi lên để form bắt
            }
        }

        // --- PHƯƠNG THỨC MỚI CHO ADMIN (Đã dùng _context - giữ nguyên) ---
        public List<RatingAdminViewModel> GetAllRatingsForAdmin()
        {
            try
            {
                var ratings = _context.Ratings
                                    .Include(r => r.Tour)
                                    .Include(r => r.User_tour)
                                    .OrderByDescending(r => r.RatingDate)
                                    .Select(r => new RatingAdminViewModel
                                    {
                                        RatingID = r.RatingID,
                                        TourName = r.Tour.Name,
                                        UserName = r.User_tour.Full_name,
                                        RatingScore = r.RatingScore,
                                        Comment = r.Comment,
                                        RatingDate = r.RatingDate
                                    })
                                    .ToList();
                return ratings;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy danh sách đánh giá: " + ex.Message);
                return new List<RatingAdminViewModel>();
            }
        }

        // --- SỬA LẠI HÀM DISPOSE ĐỂ DỌN DẸP _context ---
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}