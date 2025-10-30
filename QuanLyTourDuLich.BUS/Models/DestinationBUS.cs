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

                // Kiểm tra ràng buộc (ví dụ: có Tour nào thuộc điểm đến này không?)
                if (db.Tours.Any(t => t.DestinationID == destId))
                {
                    return false; // Không thể xóa vì đang được sử dụng
                }

                db.Destinations.Remove(dest);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi xóa điểm đến: " + ex.Message);
                return false;
            }
        }


        public void Dispose()
        {
            db.Dispose();
        }
    }
}