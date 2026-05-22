using Newtonsoft.Json;

namespace TestTask.Models;

public class CurrencyResponse {
    [JsonProperty("Date")]
    public DateTime Date { get; set; }

    [JsonProperty("NextDate")]
    public DateTime NextDate { get; set; }

    [JsonProperty("PreviousDate")]
    public DateTime PreviousDate { get; set; }

    [JsonProperty("Timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonProperty("Valute")]
    public Dictionary<string, Currency> Valute { get; set; } = new();
}
