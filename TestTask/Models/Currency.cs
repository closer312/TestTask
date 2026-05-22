using Newtonsoft.Json;

namespace TestTask.Models;


public class Currency {
    public string ID { get; set; } = string.Empty;

    [JsonProperty("NumCode")]
    public string NumCode { get; set; } = string.Empty;

    [JsonProperty("CharCode")]
    public string CharCode { get; set; } = string.Empty;

    [JsonProperty("Nominal")]
    public int Nominal { get; set; } = 1;

    [JsonProperty("Name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("Value")]
    public decimal Value { get; set; }

    [JsonProperty("Previous")]
    public decimal Previous { get; set; }

    public bool IsUserDefined { get; set; } = false;

    [JsonIgnore]
    public decimal Change => Value - Previous;
}
