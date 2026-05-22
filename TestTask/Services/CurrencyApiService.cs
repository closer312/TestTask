using Newtonsoft.Json;
using System.Net.Http;
using TestTask.Models;

namespace TestTask.Services;

public class CurrencyApiService {
    private static CurrencyApiService? _instance;
    public static CurrencyApiService Instance => _instance ??= new CurrencyApiService();

    private readonly HttpClient _httpClient;
    private const string ApiUrl = "https://www.cbr-xml-daily.ru/daily_json.js";

    private CurrencyApiService() {
        _httpClient = new HttpClient {
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    public async Task<List<Currency>?> FetchCurrenciesAsync() {
        try {
            var json = await _httpClient.GetStringAsync(ApiUrl);
            var response = JsonConvert.DeserializeObject<CurrencyResponse>(json);

            if (response?.Valute is null) return null;

            var currencies = new List<Currency>();
            foreach (var kvp in response.Valute) {
                var currency = kvp.Value;
                currency.ID = kvp.Key;
                currencies.Add(currency);
            }

            return currencies;
        }
        catch (HttpRequestException) {
            return null;
        }
        catch (TaskCanceledException) {
            return null;
        }
    }
}
