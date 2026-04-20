using Microsoft.AspNetCore.Mvc;
using MediatR;
using EMS.AttendanceService.Application.Commands;
using EMS.AttendanceService.Application.Queries;

namespace EMS.AttendanceService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public AttendanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("checkin")]
    public async Task<IActionResult> CheckIn([FromBody] CheckInCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(new { Message = "Check-in successful" });
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> CheckOut([FromBody] CheckOutCommand command)
    {
        var result = await _mediator.Send(command);
        if (!result) return BadRequest("Cannot checkout without a valid checkin for today.");
        return Ok(new { Message = "Check-out successful" });
    }

    [HttpGet("report/{employeeId:guid}")]
    public async Task<IActionResult> GetReport(Guid employeeId, [FromQuery] int year, [FromQuery] int month)
    {
        var result = await _mediator.Send(new GetAttendanceReportQuery(employeeId, year, month));
        return Ok(result);
    }
}
