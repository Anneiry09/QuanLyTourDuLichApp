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

        public bool UpdateBookingStatus(int bookingId, string newStatus)
        {
            if (bookingId <= 0 || string.IsNullOrWhiteSpace(newStatus)) return false;
            try
            {
                var booking = db.Bookings.Find(bookingId);
                if (booking == null) return false;

                // *** LOGIC CỘNG LẠI SỐ CHỖ NẾU HỦY ***
                if (booking.Status != "CANCELLED" && newStatus == "CANCELLED")
                {
                    var tour = db.Tours.Find(booking.TourID);
                    if (tour != null)
                    {
                        tour.AvailableSlots += booking.NumberOfPeople;
                        db.Entry(tour).State = EntityState.Modified;
                    }
                }
                // *** LOGIC TRỪ SỐ CHỖ NẾU XÁC NHẬN TỪ TRẠNG THÁI HỦY ***
                else if (booking.Status == "CANCELLED" && newStatus != "CANCELLED")
                {
                    var tour = db.Tours.Find(booking.TourID);
                    if (tour != null)
                    {
                        // Kiểm tra xem còn đủ chỗ không
                        if (tour.AvailableSlots < booking.NumberOfPeople)
                        {
                            // Không cho phép xác nhận lại vì đã hết chỗ
                            return false;
                        }
                        tour.AvailableSlots -= booking.NumberOfPeople;
                        db.Entry(tour).State = EntityState.Modified;
                    }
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

        public void Dispose()
        {
            db.Dispose();
        }
    }
}