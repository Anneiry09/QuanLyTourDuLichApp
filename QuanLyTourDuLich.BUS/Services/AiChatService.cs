// BUS/Services/AiChatService.cs
using System;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace QuanLyTourDuLich.BUS.Services
{
    public interface IAiChatService
    {
        Task<string> AskAsync(string systemPrompt, string userMessage);
    }

    // ============ OPENAI (primary) ============

    public class OpenAiChatService : IAiChatService
    {
        private readonly string _apiKey = ConfigurationManager.AppSettings["OpenAI_ApiKey"];
        private readonly string _baseUrl = ConfigurationManager.AppSettings["OpenAI_BaseUrl"] ?? "https://api.openai.com/v1";
        private readonly string _model = ConfigurationManager.AppSettings["OpenAI_Model"] ?? "gpt-5-mini";

        public async Task<string> AskAsync(string systemPrompt, string userMessage)
        {
            var url = $"{_baseUrl}/chat/completions";
            var http = new HttpClient();
            http.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            http.DefaultRequestHeaders.UserAgent.ParseAdd("AnneiryTravelApp/1.0");

            var payload = new
            {
                model = _model,
                max_tokens = 512,
                temperature = 0.3,
                messages = new object[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user",   content = userMessage }
                }
            };

            var body = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            const int maxRetries = 4;
            for (int attempt = 1; ; attempt++)
            {
                var res = await http.PostAsync(url, body);

                if (res.IsSuccessStatusCode)
                {
                    dynamic json = JsonConvert.DeserializeObject(await res.Content.ReadAsStringAsync());
                    return (string)json.choices[0].message.content;
                }

                // 429 => retry with backoff / Retry-After
                if ((int)res.StatusCode == 429 && attempt <= maxRetries)
                {
                    TimeSpan delay = TimeSpan.Zero;

                    if (res.Headers.TryGetValues("Retry-After", out var values))
                    {
                        if (int.TryParse(values.FirstOrDefault(), out var secs))
                            delay = TimeSpan.FromSeconds(secs < 1 ? 1 : (secs > 15 ? 15 : secs));
                    }
                    if (delay == TimeSpan.Zero)
                    {
                        // 0.5s, 1s, 2s, 4s (max 5s)
                        var backoff = TimeSpan.FromSeconds(Math.Pow(2, attempt - 1) / 2.0);
                        delay = backoff > TimeSpan.FromSeconds(5) ? TimeSpan.FromSeconds(5) : backoff;
                    }

                    await Task.Delay(delay);
                    continue;
                }

                var err = await res.Content.ReadAsStringAsync();
                throw new HttpRequestException($"HTTP {(int)res.StatusCode} {res.ReasonPhrase}: {err}");
            }
        }
    }

    // ============ OLLAMA (fallback/offline) ============

    public class OllamaChatService : IAiChatService
    {
        private readonly string _baseUrl = ConfigurationManager.AppSettings["Ollama_BaseUrl"] ?? "http://localhost:11434";
        private readonly string _model = ConfigurationManager.AppSettings["Ollama_Model"] ?? "qwen2.5";

        public async Task<string> AskAsync(string systemPrompt, string userMessage)
        {
            var url = $"{_baseUrl}/api/generate";
            var http = new HttpClient();
            var payload = new
            {
                model = _model,
                prompt = $"{systemPrompt}\n\nUser: {userMessage}\nAssistant:",
                stream = false
            };
            var res = await http.PostAsync(url, new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));
            res.EnsureSuccessStatusCode();

            dynamic json = JsonConvert.DeserializeObject(await res.Content.ReadAsStringAsync());
            return (string)json.response;
        }
    }

    // ============ RESILIENT WRAPPER (fallback 429 -> Ollama) ============

    public class ResilientAiService : IAiChatService
    {
        private readonly IAiChatService _primary, _fallback;

        public ResilientAiService(IAiChatService primary, IAiChatService fallback)
            => (_primary, _fallback) = (primary, fallback);

        public async Task<string> AskAsync(string sys, string user)
        {
            try
            {
                return await _primary.AskAsync(sys, user);
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("429"))
            {
                // Khi bị 429 quá tải -> rơi về local Ollama
                return await _fallback.AskAsync(sys, user);
            }
        }
    }

    // ============ FACTORY ============

    public static class AiChatServiceFactory
    {
        public static IAiChatService Create()
        {
            var mode = (ConfigurationManager.AppSettings["AiMode"] ?? "OpenAI").Trim().ToLowerInvariant();

            if (mode == "ollama")
                return new OllamaChatService();

            // Mặc định: OpenAI + fallback Ollama khi 429
            return new ResilientAiService(
                primary: new OpenAiChatService(),
                fallback: new OllamaChatService()
            );
        }
    }
}
