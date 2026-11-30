namespace API.DTOs.Octopus;
public class OctopusAccountResponse
{
    public required string Number { get; set; }

    public List<OctopusProperty> Properties { get; set; } = [];
}