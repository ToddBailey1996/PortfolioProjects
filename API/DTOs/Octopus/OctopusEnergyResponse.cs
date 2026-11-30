using System.Text.Json.Serialization;

public class OctopusEnergyResponse
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("previous")]
    public string? Previous { get; set; }

    [JsonPropertyName("results")]
    public List<ConsumptionData> Results { get; set; } = [];
}

public class ConsumptionData
{
    [JsonPropertyName("interval_start")]
    public DateTime PeriodFrom { get; set; }

    [JsonPropertyName("interval_end")]
    public DateTime PeriodTo { get; set; }

    [JsonPropertyName("consumption")]
    public decimal Consumption { get; set; }
}