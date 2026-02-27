using System.Text;
using System.Text.Json;
using static _3_VitourProject.Services.ClaudeAI.IClaudeAIService;

namespace _3_VitourProject.Services.ClaudeAI
{
    public class ClaudeAIService : IClaudeAIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public ClaudeAIService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["Claude:ApiKey"];
        }

        public async Task<ReviewCategoryScores> AnalyzeReviewAsync(string reviewText, int generalScore)
        {
            var prompt = $@"Aşağıdaki tur yorumunu analiz et ve sadece JSON formatında kategori puanları döndür.
Puanlar 1.0 ile 5.0 arasında olmalı. Eğer yorum ilgili kategoriyle alakasızsa genel puanı ({generalScore}) baz al.

Yorum: ""{reviewText}""
Genel Puan: {generalScore}/5

Sadece şu JSON formatını döndür, başka hiçbir şey yazma:
{{
  ""konfor"": 4.5,
  ""temizlik"": 4.0,
  ""konum"": 3.5,
  ""fiyatPerformans"": 4.0
}}";

            var requestBody = new
            {
                model = "claude-sonnet-4-20250514",
                max_tokens = 200,
                messages = new[]
                {
                    new { role = "user", content = prompt }
                }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.anthropic.com/v1/messages");
            request.Headers.Add("x-api-key", _apiKey);
            request.Headers.Add("anthropic-version", "2023-06-01");
            request.Content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            var claudeResponse = JsonSerializer.Deserialize<ClaudeApiResponse>(responseContent);
            var jsonText = claudeResponse?.content?[0]?.text ?? "{}";

            // JSON'u temizle (```json blokları varsa)
            jsonText = jsonText.Replace("```json", "").Replace("```", "").Trim();

            var scores = JsonSerializer.Deserialize<CategoryScoresRaw>(jsonText, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return new ReviewCategoryScores
            {
                KonforScore = scores?.konfor ?? generalScore,
                TemizlikScore = scores?.temizlik ?? generalScore,
                KonumScore = scores?.konum ?? generalScore,
                FiyatPerformansScore = scores?.fiyatPerformans ?? generalScore
            };
        }

        public async Task<string> GenerateReviewSummaryAsync(List<string> reviewTexts)
        {
            if (!reviewTexts.Any()) return string.Empty;

            var combinedReviews = string.Join("\n", reviewTexts.Select((r, i) => $"{i + 1}. \"{r}\""));

            var prompt = $@"Aşağıdaki tur müşteri yorumlarını analiz et ve 2-3 cümlelik Türkçe bir özet yaz.
Özet; genel memnuniyet düzeyini, öne çıkan olumlu/olumsuz noktaları ve genel eğilimi yansıtsın.
Sadece özet metnini yaz, başlık veya açıklama ekleme.

Yorumlar:
{combinedReviews}";

            var requestBody = new
            {
                model = "claude-sonnet-4-20250514",
                max_tokens = 300,
                messages = new[]
                {
                    new { role = "user", content = prompt }
                }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.anthropic.com/v1/messages");
            request.Headers.Add("x-api-key", _apiKey);
            request.Headers.Add("anthropic-version", "2023-06-01");
            request.Content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            var claudeResponse = JsonSerializer.Deserialize<ClaudeApiResponse>(responseContent);
            return claudeResponse?.content?[0]?.text ?? string.Empty;
        }

        // Claude API response deserialization için yardımcı sınıflar
        private class ClaudeApiResponse
        {
            public List<ContentBlock> content { get; set; }
        }

        private class ContentBlock
        {
            public string type { get; set; }
            public string text { get; set; }
        }

        private class CategoryScoresRaw
        {
            public double konfor { get; set; }
            public double temizlik { get; set; }
            public double konum { get; set; }
            public double fiyatPerformans { get; set; }
        }
    }

}

