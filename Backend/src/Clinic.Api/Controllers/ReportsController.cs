using Clinic.Application.Abstractions;
using Clinic.Application.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Api.Controllers;

[ApiController]
[Route("api/staff/reports")]
public sealed class ReportsController : ControllerBase
{
    private readonly IDoctorReportQueryService _reportQueryService;

    public ReportsController(IDoctorReportQueryService reportQueryService)
    {
        _reportQueryService = reportQueryService;
    }

    [HttpGet("doctors")]
    [ProducesResponseType(typeof(List<DoctorPatientReportDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<DoctorPatientReportDto>>> GetDoctorPatientReport(
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        [FromQuery] int? doctorId,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var effectiveFrom = fromDate ?? today.AddDays(-30);
        var effectiveTo = toDate ?? today;

        if (effectiveFrom > effectiveTo)
        {
            return BadRequest("fromDate must be less than or equal to toDate.");
        }

        var report = await _reportQueryService.GetDoctorPatientReportAsync(
            effectiveFrom,
            effectiveTo,
            doctorId,
            cancellationToken);

        return Ok(report);
    }
}