using System.Net.Http.Json;
using API.DTOs.Octopus;

public class OctopusEnergyService : IOctopusEnergyService
{
    private readonly HttpClient _httpClient;
    private readonly string _accountNumber;

    public OctopusEnergyService(HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _accountNumber = configuration["Octopus:AccountNumber"] ?? throw new InvalidOperationException("Octopus Account Number is missing.");
    }

    public async Task<OctopusEnergyResponse> GetElectricityConsumptionAsync(string mpan, string serialNumber, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
                var url =
            $"electricity-meter-points/{Uri.EscapeDataString(mpan)}/meters/{Uri.EscapeDataString(serialNumber)}/consumption/" +
            $"?period_from={Uri.EscapeDataString(fromDate.ToString("O"))}" +
            $"&period_to={Uri.EscapeDataString(toDate.ToString("O"))}";

        using var response = await _httpClient.GetAsync(url, cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OctopusEnergyResponse>(
            cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException(
            "Octopus returned an empty consumption response.");
    }

    public async Task<OctopusAccountResponse> GetAccountAsync(
    CancellationToken cancellationToken = default)
{
     var url = $"accounts/{Uri.EscapeDataString(_accountNumber)}/";

        using var response = await _httpClient.GetAsync(url, cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OctopusAccountResponse>(
            cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException(
            "Octopus returned an empty account response.");
}
}