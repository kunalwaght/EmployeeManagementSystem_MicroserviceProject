using MediatR;
using MassTransit;
using EMS.EventBus;
using EMS.EmployeeService.Domain.Entities;
using EMS.EmployeeService.Domain.Repositories;

namespace EMS.EmployeeService.Application.Commands;

public record CreateEmployeeCommand(
    string FirstName, 
    string LastName, 
    string Email, 
    string Phone, 
    string Address, 
    string JobTitle) : IRequest<Guid>;

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Guid>
{
    private readonly IEmployeeRepository _repository;
    private readonly IPublishEndpoint _publishEndpoint;

    public CreateEmployeeCommandHandler(IEmployeeRepository repository, IPublishEndpoint publishEndpoint)
    {
        _repository = repository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Guid> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = new Employee(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Phone,
            request.Address,
            request.JobTitle);

        await _repository.AddAsync(employee);
        await _repository.SaveChangesAsync();

        // Publish Event for other services
        var employeeCreatedEvent = new EmployeeCreatedEvent
        {
            EmployeeId = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email
        };

        await _publishEndpoint.Publish(employeeCreatedEvent, cancellationToken);

        return employee.Id;
    }
}
