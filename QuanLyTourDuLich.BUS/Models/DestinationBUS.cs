using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace QuanLyTourDuLich.BUS
{
    public class DestinationBUS
    {
        private DbConnection db = new DbConnection();

        public List<Destinations> GetAllDestinations()
        {
            return db.Destinations.OrderBy(d => d.Name).ToList();
        }

        public Destinations GetDestinationById(int destId)
        {
            return db.Destinations.Find(destId);
        }

        // --- PHƯƠNG THỨC MỚI ---
        /// <summary>
        /// Lấy thông tin một điểm đến, kèm theo danh sách các tour thuộc điểm đến đó
        /// </summary>
        public Destinations GetDestinationWithTours(int destId)
        {
            return db.Destinations
                     .Include(d => d.Tours) // Quan trọng: Lấy kèm các tour
                     .FirstOrDefault(d => d.DestinationID == destId);
        }
        // --- HẾT PHƯƠNG THỨC MỚI ---

        // --- *** HÀM MỚI (Cho yêu cầu của bạn) *** ---
        public bool CheckDestinationHasTours(int destId)
        {
            return db.Tours.Any(t => t.DestinationID == destId);
        }
        //
        // --- HÀM MỚI ĐỂ TÌM KIẾM ĐIỂM ĐẾN ---
        public List<Destinations> SearchDestinations(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return GetAllDestinations(); // Trả về tất cả nếu keyword rỗng
            }

            string keywordLower = keyword.ToLower();
            int.TryParse(keyword, out int searchId); // Thử chuyển keyword thành ID

            // Tìm kiếm trên nhiều trường
            return db.Destinations.Where(d =>
                (searchId != 0 && d.DestinationID == searchId) || // 1. Tìm theo ID
                d.Name.ToLower().Contains(keywordLower) // 2. Tìm theo Tên
            ).OrderBy(d => d.Name).ToList();
        }
        // --- HẾT HÀM MỚI ---

        public bool AddDestination(Destinations destination)
        {
            if (destination == null || string.IsNullOrWhiteSpace(destination.Name))
            {
                return false;
            }
            // Kiểm tra trùng tên nếu cần
            if (db.Destinations.Any(d => d.Name.ToLower() == destination.Name.ToLower()))
            {
                return false; // Tên đã tồn tại
            }
            try
            {
                db.Destinations.Add(destination);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi thêm điểm đến: " + ex.Message);
                return false;
            }
        }

        public bool ModifyDestination(Destinations destination)
        {
            if (destination == null || destination.DestinationID <= 0 || string.IsNullOrWhiteSpace(destination.Name))
            {
                return false;
            }
            // Kiểm tra trùng tên (khác ID hiện tại)
            if (db.Destinations.Any(d => d.Name.ToLower() == destination.Name.ToLower() && d.DestinationID != destination.DestinationID))
            {
                return false; // Tên đã tồn tại
            }
            try
            {
                var existing = db.Destinations.Find(destination.DestinationID);
                if (existing == null) return false;

                db.Entry(existing).CurrentValues.SetValues(destination);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi sửa điểm đến: " + ex.Message);
                return false;
            }
        }

        public bool RemoveDestination(int destId)
        {
            if (destId <= 0) return false;
            try
            {
                var dest = db.Destinations.Find(destId);
                if (dest == null) return false;

                db.Destinations.Remove(dest);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                // Bắt lỗi ràng buộc khóa ngoại nếu tour đang dùng
                Console.WriteLine("Lỗi xóa điểm đến: " + ex.Message);
                throw new InvalidOperationException("Xóa thất bại. Đảm bảo không có tour nào đang tham chiếu đến điểm đến này.", ex);
            }
        }


        public void Dispose()
        {
            db.Dispose();
        }
    }
}
