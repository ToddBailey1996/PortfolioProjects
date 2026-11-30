using System.Text.Json.Serialization;

namespace API.DTOs.Octopus;
public class OctopusMeter
{
    [JsonPropertyName("serial_number")]
    public required string SerialNumber { get; set; }
}