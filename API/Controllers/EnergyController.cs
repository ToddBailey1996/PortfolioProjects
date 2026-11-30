using API;
using Microsoft.AspNetCore.Mvc;

public class EnergyController : BaseApiController
{
    
    IOctopusEnergyService _octopusEnergyService;

    public EnergyController(IOctopusEnergyService octopusEnergyService)
    {
        _octopusEnergyService = octopusEnergyService;
    }

    [HttpGet("consumption")]
    public async Task<IActionResult> GetConsumption(
    DateTime fromDate,
    DateTime toDate,
    CancellationToken cancellationToken)
    {
        // Retrieve account information
    var account = await _octopusEnergyService.GetAccountAsync(cancellationToken);
    string serialNumber = "26L3042477";
    // Find the electricity meter
    var meterPoint = account.Properties
        .SelectMany(p => p.ElectricityMeterPoints)
        .FirstOrDefault();

    if (meterPoint == null)
        return NotFound("No electricity meter found.");

    var meter = meterPoint.Meters.SingleOrDefault(m => m.SerialNumber == serialNumber);

    if (meter == null)
        return NotFound("No electricity meter serial number found.");

    // Retrieve consumption
    var consumption = await _octopusEnergyService.GetElectricityConsumptionAsync(
        meterPoint.Mpan,
        meter.SerialNumber,
        fromDate,
        toDate,
        cancellationToken);

    return Ok(consumption);
    }

}