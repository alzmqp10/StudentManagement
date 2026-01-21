using System.Text;
using System.Text.Json;

namespace StudentsManagement.Services;

public class GeminiService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _apiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent";

    public GeminiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Gemini:ApiKey"] ?? throw new ArgumentNullException("Gemini:ApiKey is missing in configuration");
    }

    public async Task<string> GenerateResponseAsync(string prompt)
    {
        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        
        HttpResponseMessage response;
        try
        {
            response = await _httpClient.PostAsync($"{_apiUrl}?key={_apiKey}", jsonContent);
        }
        catch (HttpRequestException ex)
        {
            return $"Lỗi kết nối: Không thể liên hệ với máy chủ AI. ({ex.Message})";
        }
        catch (Exception ex)
        {
            return $"Lỗi hệ thống: {ex.Message}";
        }

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            return $"Lỗi API ({response.StatusCode}): {errorContent}";
        }

        var responseString = await response.Content.ReadAsStringAsync();
        var responseJson = JsonDocument.Parse(responseString);
        
        try 
        {
            var text = responseJson.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();
                
            return text ?? "Không có phản hồi.";
        }
        catch
        {
            return "Đã xảy ra lỗi khi xử lý phản hồi từ AI.";
        }
    }
}
