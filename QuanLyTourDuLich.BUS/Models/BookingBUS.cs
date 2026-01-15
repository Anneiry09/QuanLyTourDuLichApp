using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace QuanLyTourDuLich.BUS
{
    public class BookingBUS
    {
        private DbConnection db = new DbConnection();

        public List<Bookings> GetAllBookings()
        {
            return db.Bookings
                     .Include(b => b.User_tour)
                     .Include(b => b.Tours)
                     .OrderByDescending(b => b.BookingDate)
                     .ToList();
        }

        public List<Bookings> GetBookingsByUserId(string userId)
        {
            return db.Bookings
                    .Include(b => b.Tours)
                    .Where(b => b.ID_user == userId)
                    .OrderByDescending(b => b.BookingDate)
                    .ToList();
        }

        public Bookings GetBookingById(int bookingId)
        {
            return db.Bookings
                    .Include(b => b.User_tour)
                    .Include(b => b.Tours)
                    .FirstOrDefault(b => b.BookingID == bookingId);
        }


        // --- *** THAY ĐỔI: TRẢ VỀ BOOKINGS THAY VÌ BOOL *** ---
        public Bookings CreateBooking(Bookings booking)
        {
            if (booking == null || booking.TourID <= 0 || string.IsNullOrEmpty(booking.ID_user) || booking.NumberOfPeople <= 0)
            {
                return null; // Dữ liệu không hợp lệ
            }

            try
            {
                var tour = db.Tours.Find(booking.TourID);
                if (tour == null || tour.AvailableSlots < booking.NumberOfPeople)
                {
                    return null; // Hết chỗ hoặc tour không tồn tại
                }

                // Tính toán (đã làm ở form, nhưng tính lại cho chắc)
                booking.TotalPrice = tour.BasePrice * booking.NumberOfPeople;
                booking.BookingDate = DateTime.Now;
                // booking.Status đã được gán là "PENDING_PAYMENT" (hoặc "NEW") từ form

                // Giảm số chỗ
                tour.AvailableSlots -= booking.NumberOfPeople;

                // Thêm booking
                db.Bookings.Add(booking);
                // Đánh dấu tour đã bị sửa
                db.Entry(tour).State = EntityState.Modified;

                db.SaveChanges(); // Lưu

                return booking; // *** TRẢ VỀ BOOKING VỪA TẠO (ĐÃ CÓ ID) ***
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi tạo booking: " + ex.Message);
                return null; // Trả về null nếu lỗi
            }
        }

        public List<Bookings> SearchBookings(string keyword)
        {
            // Lấy query gốc (đã kèm user và tour)
            var query = db.Bookings
                          .Include(b => b.User_tour)
                          .Include(b => b.Tours)
                          .AsQueryable();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return query.OrderByDescending(b => b.BookingDate).ToList();
            }

            string keywordLower = keyword.ToLower();
            int.TryParse(keyword, out int searchId); // Thử chuyển keyword thành ID

            // Lọc trong C# (LINQ to Objects)
            // (Lọc SQL trực tiếp sẽ phức tạp hơn vì .ToLower() và .TryParse)
            var allBookings = query.ToList();

            var filteredBookings = allBookings.Where(b =>
                (searchId != 0 && b.BookingID == searchId) || // 1. Tìm theo Booking ID
                (b.User_tour?.Full_name ?? "").ToLower().Contains(keywordLower) || // 2. Tìm theo Tên User
                (b.Tours?.Name ?? "").ToLower().Contains(keywordLower) // 3. Tìm theo Tên Tour
            ).OrderByDescending(b => b.BookingDate)
             .ToList();

            return filteredBookings;
        }

        public bool UpdateBookingStatus(int bookingId, string newStatus)
        {
            if (bookingId <= 0 || string.IsNullOrWhiteSpace(newStatus)) return false;
            try
            {
                var booking = db.Bookings.Find(bookingId);
                if (booking == null) return false;

                // --- *** YÊU CẦU MỚI: CHẶN CẬP NHẬT KHI ĐÃ HỦY *** ---
                // Nếu trạng thái hiện tại đã là CANCELLED, không cho phép bất kỳ thay đổi nào nữa.
                if (booking.Status == "CANCELLED")
                {
                    return false;
                }
                // ---------------------------------------------------

                // *** LOGIC CỘNG LẠI SỐ CHỖ NẾU HỦY ***
                // Logic này chỉ chạy khi (booking.Status != "CANCELLED") VÀ (newStatus == "CANCELLED")
                if (newStatus == "CANCELLED")
                {
                    var tour = db.Tours.Find(booking.TourID);
                    if (tour != null)
                    {
                        tour.AvailableSlots += booking.NumberOfPeople;
                        db.Entry(tour).State = EntityState.Modified;
                    }
                }

                // *** ĐÃ XÓA LOGIC "else if (booking.Status == "CANCELLED"..." VÌ YÊU CẦU MỚI ***

                // Nếu chuyển sang CONFIRMED (từ NEW hoặc PENDING), kiểm tra lại số chỗ cho chắc
                // (Mặc dù chỗ đã bị trừ khi tạo, nhưng nên check lại)
                if (newStatus == "CONFIRMED" && (booking.Status == "NEW" || booking.Status == "PENDING_PAYMENT"))
                {
                    var tour = db.Tours.Find(booking.TourID);
                    if (tour == null) return false; // Tour bị xóa?

                    // Check này có thể không cần thiết nếu bạn đã trừ chỗ khi tạo
                    // if (tour.AvailableSlots < 0) {
                    //    // Xử lý tình huống âm chỗ (có thể không cho confirm)
                    //    return false;
                    // }
                }

                booking.Status = newStatus;
                db.Entry(booking).State = EntityState.Modified;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi cập nhật trạng thái booking: " + ex.Message);
                return false;
            }
        }
        // --- *** HÀM MỚI CHO BÁO CÁO *** ---
        /// <summary>
        /// Lấy tất cả các booking ĐÃ XÁC NHẬN (CONFIRMED) trong một năm cụ thể.
        /// Chỉ booking đã xác nhận mới được tính vào doanh thu.
        /// </summary>
        public List<Bookings> GetConfirmedBookingsByYear(int year)
        {
            return db.Bookings
                .Where(b => b.Status == "CONFIRMED" && b.BookingDate.Year == year)
                .ToList();
        }
        // --- *** HẾT HÀM MỚI *** ---


        public void Dispose()
        {
            db.Dispose();
        }
    }
}
