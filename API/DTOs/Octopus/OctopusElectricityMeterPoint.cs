namespace API.DTOs.Octopus;
public class OctopusElectricityMeterPoint
{
    public required string Mpan { get; set; }

    public List<OctopusMeter> Meters { get; set; } = [];
}