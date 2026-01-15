using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using QuanLyTourDuLich.DAL.Models;

namespace QuanLyTourDuLich.BUS.Services
{
    public class AiToolRouter
    {
        private readonly TourBUS _toursBUS = new TourBUS();
        private readonly BookingBUS _bookingBUS = new BookingBUS();

        // Ví dụ parse lệnh trong text của AI: [[SEARCH_TOURS: keyword=...; month=...; budget=...]]
        private static readonly Regex ToolPattern = new Regex(@"\[\[(?<name>[A-Z_]+):(?<args>.*?)\]\]",
            RegexOptions.Compiled | RegexOptions.Singleline);

        public async Task<string> HandleToolsAsync(string aiText)
        {
            if (string.IsNullOrWhiteSpace(aiText)) return aiText;

            var matches = ToolPattern.Matches(aiText);
            string result = aiText;

            foreach (Match m in matches)
            {
                var name = m.Groups["name"].Value.Trim();
                var args = m.Groups["args"].Value.Trim();
                string toolOutput;
                switch (name)
                {
                    case "SEARCH_TOURS":
                        toolOutput = SearchToursTool(args);
                        break;

                    case "CREATE_VIETQR":
                        toolOutput = CreateVietQrTool(args);
                        break;

                    case "CHECK_BOOKING":
                        toolOutput = CheckBookingTool(args);
                        break;

                    default:
                        toolOutput = $"(Tool không hỗ trợ: {name})";
                        break;
                }

                result = result.Replace(m.Value, toolOutput);
            }
            await Task.CompletedTask;
            return result;
        }

        private string SearchToursTool(string args)
        {
            // parse đơn giản
            var kv = ParseArgs(args);
            var keyword = kv.TryGetValue("keyword", out var k) ? k : "";
            var month = kv.TryGetValue("month", out var mm) && int.TryParse(mm, out var im) ? (int?)im : null;
            var budget = kv.TryGetValue("budget", out var b) && decimal.TryParse(b, out var db) ? (decimal?)db : null;

            var criteria = new TourSearchCriteria
            {
                Keyword = keyword,
                IsActive = true,
                HidePastTours = true
            };

            var list = _toursBUS.SearchAvailableCustomerTours(criteria);
            if (month.HasValue) list = list.FindAll(t => t.StartDate.Month == month.Value);
            if (budget.HasValue) list = list.FindAll(t => t.BasePrice <= budget.Value);

            if (list.Count == 0) return "(Không tìm thấy tour phù hợp)";
            int take = Math.Min(5, list.Count);
            var lines = new System.Text.StringBuilder();
            lines.AppendLine("Kết quả gợi ý:");
            for (int i = 0; i < take; i++)
            {
                var t = list[i];
                lines.AppendLine($"- {t.Name} | {t.StartDate:dd/MM} | {t.BasePrice:N0}đ | {t.AvailableSlots} chỗ");
            }
            return lines.ToString();
        }

        private string CreateVietQrTool(string args)
        {
            var kv = ParseArgs(args);
            if (!kv.TryGetValue("amount", out var a) || !long.TryParse(a, out long amount))
                return "(Thiếu amount)";
            var memo = kv.TryGetValue("memo", out var m) ? m : "TOUR";
            // thay bằng info thật của bạn
            const string BANK_ID = "970422";
            const string ACCOUNT_NO = "0359228018";
            const string ACCOUNT_NAME = "NGUYEN DANG AN";

            string encMemo = Uri.EscapeDataString(memo);
            var url = $"https://img.vietqr.io/image/{BANK_ID}-{ACCOUNT_NO}-compact2.png?amount={amount}&addInfo={encMemo}&accountName={Uri.EscapeDataString(ACCOUNT_NAME)}";
            return $"(QR): {url}";
        }

        private string CheckBookingTool(string args)
        {
            var kv = ParseArgs(args);
            if (!kv.TryGetValue("bookingId", out var bId) || !int.TryParse(bId, out int bookingId))
                return "(Thiếu bookingId)";
            var b = _bookingBUS.GetBookingById(bookingId);
            if (b == null) return "(Không tìm thấy booking)";
            var tourName = b.Tours?.Name ?? "N/A";
            return $"Booking #{b.BookingID}: {tourName} | {b.Status} | {b.BookingDate:dd/MM/yyyy} | {b.TotalPrice:N0}đ";
        }

        private static System.Collections.Generic.Dictionary<string, string> ParseArgs(string args)
        {
            var dict = new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var parts = args.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts)
            {
                var idx = p.IndexOf('=');
                if (idx > 0)
                {
                    var key = p.Substring(0, idx).Trim();
                    var val = p.Substring(idx + 1).Trim();
                    dict[key] = val;
                }
            }
            return dict;
        }
    }
}
