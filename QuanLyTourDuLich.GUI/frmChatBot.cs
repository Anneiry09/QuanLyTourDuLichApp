using System;
using System.Configuration;
using System.Text;
using System.Windows.Forms;
using QuanLyTourDuLich.BUS.Services;
using QuanLyTourDuLich.DAL.Models;

namespace QuanLyTourDuLich.GUI
{
    public partial class frmChatBot : Form
    {
        private readonly IAiChatService _ai;
        private readonly AiToolRouter _router = new AiToolRouter();
        private readonly User_tour _currentUser;

        public frmChatBot(User_tour currentUser)
        {
            InitializeComponent();
            _ai = AiChatServiceFactory.Create();
            _currentUser = currentUser;

            // UI init
            this.AcceptButton = btnSend;
            rtbConversation.ReadOnly = true;
            rtbConversation.BackColor = System.Drawing.Color.White;
            lblModel.Text = "AI: " + (ConfigurationManager.AppSettings["AiMode"] ?? "OpenAI");
        }

        private string BuildSystemPrompt()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Bạn là trợ lý du lịch cho ứng dụng WinForms 'QuanLyTourDuLich'.");
            sb.AppendLine("Bạn hỗ trợ khách tìm tour, tư vấn lịch trình, tạo VietQR, kiểm tra booking.");
            sb.AppendLine("Khi cần thao tác với hệ thống, chèn lệnh dưới dạng [[TOOL: args]]:");
            sb.AppendLine("- [[SEARCH_TOURS: keyword=Da Nang; month=12; budget=5000000]]");
            sb.AppendLine("- [[CREATE_VIETQR: amount=1500000; memo=BK1023 AN]]");
            sb.AppendLine("- [[CHECK_BOOKING: bookingId=101]]");
            if (_currentUser != null)
                sb.AppendLine($"Người dùng hiện tại: ID={_currentUser.ID_user}, Name={_currentUser.Full_name}, Email={_currentUser.Email}");
            return sb.ToString();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            var msg = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;

            btnSend.Enabled = false;     // chặn spam
            txtInput.Enabled = false;

            Append("Bạn", msg);
            txtInput.Clear();

            try
            {
                var sys = BuildSystemPrompt();
                var aiText = await _ai.AskAsync(sys, msg);
                aiText = await _router.HandleToolsAsync(aiText);
                Append("AI", aiText);
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("429"))
            {
                Append("AI", "Hệ thống đang quá tải, mình vừa chờ & thử lại rồi. Nếu vẫn không được, thử lại sau ít phút hoặc bật chế độ Ollama.");
            }
            catch (Exception ex)
            {
                Append("AI", "Xin lỗi, hiện chưa phản hồi được. (" + ex.Message + ")");
            }
            finally
            {
                btnSend.Enabled = true;
                txtInput.Enabled = true;
                txtInput.Focus();
            }
        }

        private void Append(string who, string content)
        {
            rtbConversation.SelectionStart = rtbConversation.TextLength;
            rtbConversation.SelectedText = $"{who}: {content}\r\n\r\n";
            rtbConversation.SelectionStart = rtbConversation.TextLength;
            rtbConversation.ScrollToCaret();
        }
    }
}
