using Microsoft.AspNetCore.Mvc;
using MediatR;
using EMS.LeaveManagementService.Application.Commands;
using EMS.LeaveManagementService.Application.Queries;

namespace EMS.LeaveManagementService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaveRequestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeaveRequestsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("request")]
    public async Task<IActionResult> SubmitLeaveRequest([FromBody] SubmitLeaveRequestCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(new { RequestId = result, Message = "Leave request submitted successfully" });
    }

    [HttpPut("approve/{requestId:guid}")]
    public async Task<IActionResult> ApproveLeaveRequest(Guid requestId)
    {
        var command = new ApproveLeaveRequestCommand(requestId);
        var result = await _mediator.Send(command);
        
        if (!result) return NotFound("Leave request not found");

        return Ok(new { Message = "Leave request approved and event published" });
    }

    [HttpGet("employee/{employeeId:guid}")]
    public async Task<IActionResult> GetEmployeeLeaveRequests(Guid employeeId)
    {
        var result = await _mediator.Send(new GetEmployeeLeaveRequestsQuery(employeeId));
        return Ok(result);
    }
}
