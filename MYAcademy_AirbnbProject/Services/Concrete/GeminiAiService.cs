using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MYAcademy_AirbnbProject.Dtos.AiDtos;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class GeminiAiService : IAiService
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        private readonly HttpClient _httpClient;
        private readonly GeminiSettings _settings;
        private readonly ILogger<GeminiAiService> _logger;

        public GeminiAiService(HttpClient httpClient, IOptions<GeminiSettings> settings, ILogger<GeminiAiService> logger)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
            _logger = logger;
            _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds);
        }

        public bool IsConfigured => !string.IsNullOrWhiteSpace(_settings.ApiKey);

        public async Task<AiResult<T>> GenerateJsonAsync<T>(string instruction, string input, CancellationToken cancellationToken = default)
        {
            if (!IsConfigured) return AiResult<T>.Fail(AiErrors.NotConfigured);

            var body = new
            {
                systemInstruction = new { parts = new[] { new { text = instruction } } },
                contents = new[] { new { role = "user", parts = new[] { new { text = input } } } },
                generationConfig = new { temperature = 0.3, responseMimeType = "application/json" }
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, $"models/{_settings.Model}:generateContent")
            {
                Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            };
            request.Headers.Add("x-goog-api-key", _settings.ApiKey);

            try
            {
                using var response = await _httpClient.SendAsync(request, cancellationToken);
                var raw = await response.Content.ReadAsStringAsync(cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Gemini isteği başarısız: {Status} {Body}", (int)response.StatusCode, raw.Length > 300 ? raw[..300] : raw);
                    return AiResult<T>.Fail(response.StatusCode == HttpStatusCode.TooManyRequests ? AiErrors.RateLimited : AiErrors.Unavailable);
                }

                using var doc = JsonDocument.Parse(raw);
                var text = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
                if (string.IsNullOrWhiteSpace(text)) return AiResult<T>.Fail(AiErrors.BadResponse);

                text = text.Trim();
                if (text.StartsWith("```")) text = text.Trim('`').Replace("json", "", StringComparison.OrdinalIgnoreCase).Trim();
                var data = JsonSerializer.Deserialize<T>(text, JsonOptions);
                return data == null ? AiResult<T>.Fail(AiErrors.BadResponse) : AiResult<T>.Ok(data);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogWarning(ex, "Gemini servisine ulaşılamadı.");
                return AiResult<T>.Fail(AiErrors.Unavailable);
            }
            catch (Exception ex) when (ex is JsonException or KeyNotFoundException or IndexOutOfRangeException or InvalidOperationException)
            {
                _logger.LogWarning(ex, "Gemini yanıtı çözümlenemedi.");
                return AiResult<T>.Fail(AiErrors.BadResponse);
            }
        }
    }
}
