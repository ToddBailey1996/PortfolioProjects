using API.DTOs.Octopus;

public interface IOctopusEnergyService
{
    Task<OctopusEnergyResponse> GetElectricityConsumptionAsync(string mpan, string serialNumber, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    Task<OctopusAccountResponse> GetAccountAsync(CancellationToken cancellationToken = default);
}