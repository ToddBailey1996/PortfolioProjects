using System.Text.Json.Serialization;

namespace API.DTOs.Octopus;
public class OctopusProperty
{
    [JsonPropertyName("address_line_1")]
    public string AddressLine1 { get; set; } = string.Empty;

    [JsonPropertyName("postcode")]
    public required string Postcode { get; set; }

[JsonPropertyName("electricity_meter_points")]
    public List<OctopusElectricityMeterPoint>
        ElectricityMeterPoints { get; set; } = [];
}