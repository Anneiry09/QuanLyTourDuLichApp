using QuanLyTourDuLich.DAL.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions; // *** THÊM THƯ VIỆN NÀY ***

namespace QuanLyTourDuLich.BUS
{
    public class UserBUS
    {
        private DbConnection db = new DbConnection();
        public User_tour Login(string usernameOrEmail, string password)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }
            var user = db.User_tour.FirstOrDefault(u => u.Username == usernameOrEmail || u.Email == usernameOrEmail);
            if (user != null && System.Web.Helpers.Crypto.VerifyHashedPassword(user.Pass_word, password))
            {
                return user;
            }
            return null;
        }

        public bool Register(string fullName, string username, string email, string phone, string password, string confirm)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || password != confirm)
            {
                throw new ArgumentException("Dữ liệu nhập vào không hợp lệ.");
            }
            if (password.Length < 6)
            {
                throw new ArgumentException("Mật khẩu phải có ít nhất 6 ký tự.");
            }
            if (db.User_tour.Any(u => u.Username == username))
            {
                throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
            }
            if (db.User_tour.Any(u => u.Email == email))
            {
                throw new InvalidOperationException("Email đã tồn tại.");
            }

            int? phoneNumber = null;
            if (!string.IsNullOrEmpty(phone))
            {
                if (int.TryParse(phone, out int p)) { phoneNumber = p; }
                else { throw new ArgumentException("Số điện thoại không hợp lệ."); }
            }

            try
            {
                var newUser = new User_tour
                {
                    ID_user = GenerateNewUserID(),
                    Full_name = fullName,
                    Username = username,
                    Email = email,
                    Phone = phoneNumber,
                    Pass_word = System.Web.Helpers.Crypto.HashPassword(password),
                    IsAdmin = false
                };
                db.User_tour.Add(newUser);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi đăng ký: " + ex.Message);
                throw new Exception("Đã xảy ra lỗi trong quá trình đăng ký.", ex);
            }
        }


        public User_tour AdminCreateUser(User_tour user, string defaultPassword)
        {
            // Validate đầu vào
            if (user == null || string.IsNullOrWhiteSpace(user.Username) ||
                string.IsNullOrWhiteSpace(user.Full_name) || string.IsNullOrWhiteSpace(user.Email) ||
                string.IsNullOrWhiteSpace(defaultPassword) || defaultPassword.Length < 6)
            {
                throw new ArgumentException("Thông tin user hoặc mật khẩu mặc định không hợp lệ.");
            }

            // Kiểm tra trùng lặp
            if (db.User_tour.Any(u => u.Username == user.Username))
            {
                throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
            }
            if (db.User_tour.Any(u => u.Email == user.Email))
            {
                throw new InvalidOperationException("Email đã tồn tại.");
            }

            try
            {
                // Tạo user mới
                user.ID_user = GenerateNewUserID(); // Dùng hàm tạo ID của bạn
                user.Pass_word = System.Web.Helpers.Crypto.HashPassword(defaultPassword); // Hash mật khẩu
                // Các trường khác (FullName, Email, Phone, IsAdmin) đã được gán từ form

                db.User_tour.Add(user);
                db.SaveChanges();
                return user; // Trả về user đã tạo
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi Admin tạo user: " + ex.Message);
                throw new Exception("Đã xảy ra lỗi trong quá trình tạo user.", ex);
            }
        }

        // --- HÀM MỚI: Admin cập nhật User ---
        public bool AdminUpdateUser(User_tour userToUpdate)
        {
            if (userToUpdate == null || string.IsNullOrWhiteSpace(userToUpdate.ID_user))
            {
                throw new ArgumentException("Thiếu thông tin user để cập nhật.");
            }

            try
            {
                var user = db.User_tour.Find(userToUpdate.ID_user);
                if (user == null)
                {
                    throw new InvalidOperationException("Không tìm thấy user để cập nhật.");
                }

                // Kiểm tra email trùng lặp (nếu email bị thay đổi)
                if (user.Email != userToUpdate.Email &&
                    db.User_tour.Any(u => u.Email == userToUpdate.Email && u.ID_user != userToUpdate.ID_user))
                {
                    throw new InvalidOperationException("Email mới đã được sử dụng bởi tài khoản khác.");
                }

                // Cập nhật các trường
                user.Full_name = userToUpdate.Full_name;
                user.Email = userToUpdate.Email;
                user.Phone = userToUpdate.Phone;
                user.IsAdmin = userToUpdate.IsAdmin;

                // Đánh dấu là đã sửa
                db.Entry(user).State = EntityState.Modified;

                // Ngăn không cho các trường này bị update
                db.Entry(user).Property(u => u.Pass_word).IsModified = false;
                db.Entry(user).Property(u => u.Username).IsModified = false;
                db.Entry(user).Property(u => u.ResetPasswordToken).IsModified = false;
                db.Entry(user).Property(u => u.ResetPasswordTokenExpiry).IsModified = false;

                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi Admin cập nhật user: " + ex.Message);
                // Ném lại lỗi để form có thể bắt
                throw;
            }
        }

        private string GenerateNewUserID()
        {
            var lastUser = db.User_tour
                              .Where(u => u.ID_user.StartsWith("U"))
                              .OrderByDescending(u => u.ID_user)
                              .FirstOrDefault();
            int newIdNum = 1;
            if (lastUser != null)
            {
                try
                {
                    string lastIdNumPart = lastUser.ID_user.Substring(1);
                    if (int.TryParse(lastIdNumPart, out int lastIdNum)) { newIdNum = lastIdNum + 1; }
                }
                catch { newIdNum = 1; }
            }
            return "U" + newIdNum.ToString("D7");
        }

        // --- *** HÀM MỚI ĐỂ KIỂM TRA EMAIL *** ---
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            try
            {
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException) { return false; }
        }


        public User_tour GetUserById(string userId) { return db.User_tour.Find(userId); }
        public User_tour GetUserByUsernameOrEmail(string usernameOrEmail) { return db.User_tour.FirstOrDefault(u => u.Username == usernameOrEmail || u.Email == usernameOrEmail); }

        public bool UpdateProfile(string userId, string fullName, string email, string phone)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email)) { return false; }
            int? phoneNumber = null;
            if (!string.IsNullOrEmpty(phone))
            {
                if (int.TryParse(phone, out int p)) { phoneNumber = p; }
                else { throw new ArgumentException("Số điện thoại không hợp lệ."); }
            }
            try
            {
                var user = db.User_tour.Find(userId);
                if (user == null) return false;
                if (user.Email != email && db.User_tour.Any(u => u.Email == email && u.ID_user != userId))
                {
                    throw new InvalidOperationException("Email mới đã được sử dụng bởi tài khoản khác.");
                }
                user.Full_name = fullName;
                user.Email = email;
                user.Phone = phoneNumber;
                db.Entry(user).State = EntityState.Modified;
                db.Entry(user).Property(u => u.Pass_word).IsModified = false;
                db.Entry(user).Property(u => u.IsAdmin).IsModified = false;
                db.Entry(user).Property(u => u.Username).IsModified = false;
                db.Entry(user).Property(u => u.ResetPasswordToken).IsModified = false;
                db.Entry(user).Property(u => u.ResetPasswordTokenExpiry).IsModified = false;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi cập nhật profile: " + ex.Message);
                throw new Exception("Đã xảy ra lỗi khi cập nhật thông tin.", ex);
            }
        }

        public bool ChangePassword(string userId, string oldPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(oldPassword) ||
                string.IsNullOrWhiteSpace(newPassword) || newPassword != confirmPassword || newPassword.Length < 6)
            {
                throw new ArgumentException("Dữ liệu nhập vào không hợp lệ.");
            }
            try
            {
                var user = db.User_tour.Find(userId);
                if (user == null) return false;
                if (!System.Web.Helpers.Crypto.VerifyHashedPassword(user.Pass_word, oldPassword))
                {
                    throw new InvalidOperationException("Mật khẩu cũ không đúng.");
                }
                user.Pass_word = System.Web.Helpers.Crypto.HashPassword(newPassword);
                db.Entry(user).State = EntityState.Modified;
                db.Entry(user).Property(u => u.Full_name).IsModified = false;
                db.Entry(user).Property(u => u.Email).IsModified = false;
                db.Entry(user).Property(u => u.Phone).IsModified = false;
                db.Entry(user).Property(u => u.IsAdmin).IsModified = false;
                db.Entry(user).Property(u => u.Username).IsModified = false;
                db.Entry(user).Property(u => u.ResetPasswordToken).IsModified = false;
                db.Entry(user).Property(u => u.ResetPasswordTokenExpiry).IsModified = false;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi đổi mật khẩu: " + ex.Message);
                throw new Exception("Đã xảy ra lỗi khi đổi mật khẩu.", ex);
            }
        }

        public bool InitiatePasswordReset(string email, out string resetToken)
        {
            resetToken = null;
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var user = db.User_tour.FirstOrDefault(u => u.Email == email);
                if (user == null) return false;
                resetToken = Guid.NewGuid().ToString("N");
                user.ResetPasswordToken = resetToken;
                user.ResetPasswordTokenExpiry = DateTime.Now.AddMinutes(15);
                db.Entry(user).State = EntityState.Modified;
                db.Entry(user).Property(u => u.Pass_word).IsModified = false;
                db.Entry(user).Property(u => u.Full_name).IsModified = false;
                db.Entry(user).Property(u => u.Phone).IsModified = false;
                db.Entry(user).Property(u => u.IsAdmin).IsModified = false;
                db.Entry(user).Property(u => u.Username).IsModified = false;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi tạo token quên mật khẩu: " + ex.Message);
                throw new Exception("Đã xảy ra lỗi khi tạo mã khôi phục.", ex);
            }
        }

        public bool ResetPasswordByToken(string token, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(newPassword) ||
                newPassword != confirmPassword || newPassword.Length < 6)
            {
                throw new ArgumentException("Dữ liệu nhập vào không hợp lệ.");
            }
            try
            {
                var user = db.User_tour.FirstOrDefault(u => u.ResetPasswordToken == token && u.ResetPasswordTokenExpiry > DateTime.Now);
                if (user == null) { return false; }
                user.Pass_word = System.Web.Helpers.Crypto.HashPassword(newPassword);
                user.ResetPasswordToken = null;
                user.ResetPasswordTokenExpiry = null;
                db.Entry(user).State = EntityState.Modified;
                db.Entry(user).Property(u => u.Full_name).IsModified = false;
                db.Entry(user).Property(u => u.Phone).IsModified = false;
                db.Entry(user).Property(u => u.IsAdmin).IsModified = false;
                db.Entry(user).Property(u => u.Username).IsModified = false;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi reset mật khẩu bằng token: " + ex.Message);
                throw new Exception("Đã xảy ra lỗi khi đặt lại mật khẩu.", ex);
            }
        }

        public bool SendResetEmail(string toEmail, string resetToken)
        {
            try
            {
                var fromEmail = ConfigurationManager.AppSettings["SmtpUser"];
                var fromPassword = ConfigurationManager.AppSettings["SmtpPass"];
                var fromName = ConfigurationManager.AppSettings["FromName"] ?? "Anneiry Travel Support";
                var smtpHost = ConfigurationManager.AppSettings["SmtpHost"];
                var smtpPort = ConfigurationManager.AppSettings["SmtpPort"];
                var enableSsl = ConfigurationManager.AppSettings["SmtpEnableSsl"];

                if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(fromPassword) ||
                    string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpPort) || string.IsNullOrEmpty(enableSsl))
                {
                    Console.WriteLine("Lỗi: Chưa cấu hình đầy đủ thông tin SMTP trong App.config");
                    throw new ConfigurationErrorsException("Chưa cấu hình đầy đủ SMTP trong App.config");
                }
                if (!int.TryParse(smtpPort, out int port)) { throw new ConfigurationErrorsException("SmtpPort trong App.config phải là số."); }
                if (!bool.TryParse(enableSsl, out bool useSsl)) { throw new ConfigurationErrorsException("SmtpEnableSsl trong App.config phải là true hoặc false."); }

                var smtpClient = new SmtpClient(smtpHost, port)
                {
                    Credentials = new NetworkCredential(fromEmail, fromPassword),
                    EnableSsl = useSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Timeout = 10000
                };
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName),
                    Subject = "Khôi phục mật khẩu tài khoản Anneiry Travel",
                    Body = $"<p>Bạn đã yêu cầu khôi phục mật khẩu cho tài khoản Anneiry Travel.</p>" +
                           $"<p>Mã khôi phục của bạn là:</p>" +
                           $"<p style='font-size: 18px; font-weight: bold; letter-spacing: 2px;'>{resetToken}</p>" +
                           $"<p>Vui lòng sao chép mã này và nhập vào ứng dụng để đặt lại mật khẩu của bạn.</p>" +
                           $"<p>Mã này có hiệu lực trong vòng 15 phút.</p>" +
                           $"<p>Nếu bạn không yêu cầu điều này, vui lòng bỏ qua email này.</p>",
                    IsBodyHtml = true,
                };
                mailMessage.To.Add(toEmail);
                smtpClient.Send(mailMessage);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi gửi email đến {toEmail}: " + ex.ToString());
                return false;
            }
        }

        public List<User_tour> GetAllUsers()
        {
            return db.User_tour.OrderBy(u => u.Username).ToList();
        }

        // --- HÀM MỚI ĐỂ TÌM KIẾM USER ---
        public List<User_tour> SearchUsers(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return GetAllUsers(); // Trả về tất cả nếu keyword rỗng
            }

            string keywordLower = keyword.ToLower();

            // Tìm kiếm trên nhiều trường
            return db.User_tour.Where(u =>
                u.ID_user.Contains(keyword) || // 1. Tìm theo ID
                u.Username.ToLower().Contains(keywordLower) || // 2. Tìm theo Username
                u.Full_name.ToLower().Contains(keywordLower) || // 3. Tìm theo Họ tên
                u.Email.ToLower().Contains(keywordLower) // 4. Tìm theo Email
            ).OrderBy(u => u.Username).ToList();
        }

        public bool DeleteUser(string userId)
        {
            try
            {
                var user = db.User_tour.Find(userId);
                if (user == null) return false;
                var bookings = db.Bookings.Where(b => b.ID_user == userId).ToList();
                if (bookings.Any())
                {
                    throw new InvalidOperationException("Không thể xóa người dùng này vì họ đã có booking.");
                }
                db.User_tour.Remove(user);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi xóa user: " + ex.Message);
                throw new Exception("Đã xảy ra lỗi khi xóa người dùng.", ex);
            }
        }

        public void Dispose()
        {
            db.Dispose();
        }
    }
}