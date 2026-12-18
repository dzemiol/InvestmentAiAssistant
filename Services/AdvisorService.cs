using Newtonsoft.Json;
using InvestmentAiAssistant.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace InvestmentAiAssistant.Services;

public class AdvisorService
{
    private readonly HttpClient _http;
    private readonly string _openAiKey;
    private MarketData _currentData = new("NATGAS", 0, 50, DateTime.Now);
    public event Action? OnPriceUpdated;

    public AdvisorService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _http.DefaultRequestHeaders.Clear();
        _http.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        _http.DefaultRequestHeaders.Add("Accept", "*/*");

        _openAiKey = config["OpenAI:ApiKey"] ?? "";
        _ = StartPriceMonitor();
    }

    private async Task StartPriceMonitor()
    {
        while (true)
        {
            await RefreshData();
            await Task.Delay(30000); // Odświeżanie co 30 sekund
        }
    }

    private async Task RefreshData()
    {
        try
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var url = $"https://query1.finance.yahoo.com/v8/finance/chart/NG=F?interval=1m&range=1d&_={timestamp}";
            var response = await _http.GetAsync(url);

            if (!response.IsSuccessStatusCode) return;

            var content = await response.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<dynamic>(content);
            var quotes = data.chart.result[0].indicators.quote[0].close;

            decimal lastPrice = 0;
            for (int i = quotes.Count - 1; i >= 0; i--)
            {
                if (quotes[i] != null) { lastPrice = (decimal)quotes[i]; break; }
            }

            _currentData = new MarketData("NATGAS", lastPrice, CalculateRSI(quotes), DateTime.Now);
            OnPriceUpdated?.Invoke();
        }
        catch (Exception ex) { Console.WriteLine($"Błąd: {ex.Message}"); }
    }

    private decimal CalculateRSI(dynamic quotes)
    {
        List<decimal> prices = new();
        foreach (var q in quotes) if (q != null) prices.Add((decimal)q);
        if (prices.Count < 15) return 50;

        decimal gains = 0, losses = 0;
        var startIdx = Math.Max(1, prices.Count - 15);
        for (int i = startIdx; i < prices.Count; i++)
        {
            var diff = prices[i] - prices[i - 1];
            if (diff >= 0) gains += diff; else losses -= diff;
        }
        if (losses == 0) return 100;
        decimal rs = (gains / 14) / (losses / 14);
        return 100 - (100 / (1 + rs));
    }

    public Task<MarketData> GetNatgasData() => Task.FromResult(_currentData);

    public async Task<string> GetInvestorRecommendation(decimal price, decimal rsi)
    {
        if (string.IsNullOrEmpty(_openAiKey))
            return "Błąd: Nie znaleziono klucza OpenAI w appsettings.json!";

        var prompt = $@"Jesteś traderem. NATGAS: Cena {price}, RSI: {rsi:F2}. 
                  Wydaj decyzję [KUPUJ/SPRZEDAJ/CZEKAJ], TP/SL i powód.";

        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");

            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _openAiKey.Trim());

            var requestBody = new
            {
                model = "gpt-4o-mini",
                messages = new[] {
                new { role = "system", content = "Odpowiadaj krótko i konkretnie." },
                new { role = "user", content = prompt }
            },
                max_tokens = 200
            };

            request.Content = JsonContent.Create(requestBody);

            var response = await _http.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorInfo = await response.Content.ReadAsStringAsync();
                return $"Błąd API ({response.StatusCode}): {errorInfo}";
            }

            using var doc = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonDocument>();
            return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "Brak odpowiedzi.";
        }
        catch (Exception ex)
        {
            return $"Błąd połączenia: {ex.Message}";
        }
    }
}