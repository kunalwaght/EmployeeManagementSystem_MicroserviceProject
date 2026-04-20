using Microsoft.AspNetCore.Mvc;
using MediatR;
using EMS.DepartmentService.Application.Commands;
using EMS.DepartmentService.Application.Queries;

namespace EMS.DepartmentService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DepartmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(new { Id = result });
    }

    [HttpGet]
    public async Task<IActionResult> GetAllDepartments()
    {
        var result = await _mediator.Send(new GetAllDepartmentsQuery());
        return Ok(result);
    }

    [HttpPost("{departmentId:guid}/assign-employee/{employeeId:guid}")]
    public async Task<IActionResult> AssignEmployee(Guid departmentId, Guid employeeId)
    {
        var command = new AssignEmployeeToDepartmentCommand(departmentId, employeeId);
        var result = await _mediator.Send(command);
        
        if (!result) return NotFound("Department not found");

        return Ok(new { Message = "Employee assigned successfully to department" });
    }
}
