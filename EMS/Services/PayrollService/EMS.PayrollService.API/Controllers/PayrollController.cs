using Microsoft.AspNetCore.Mvc;
using MediatR;
using EMS.PayrollService.Application.Commands;
using EMS.PayrollService.Application.Queries;

namespace EMS.PayrollService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PayrollController : ControllerBase
{
    private readonly IMediator _mediator;

    public PayrollController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("calculate")]
    public async Task<IActionResult> CalculateSalary([FromBody] CalculateSalaryCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(new { PayslipId = result, Message = "Salary calculated and payslip generated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("payslip/{employeeId:guid}")]
    public async Task<IActionResult> GetPayslip(Guid employeeId, [FromQuery] int month, [FromQuery] int year)
    {
        var result = await _mediator.Send(new GetPayslipQuery(employeeId, month, year));
        if (result == null) return NotFound("Payslip not found for the specified period.");
        
        return Ok(result);
    }
}
