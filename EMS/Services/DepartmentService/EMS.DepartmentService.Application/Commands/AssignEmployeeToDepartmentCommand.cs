using MediatR;
using EMS.DepartmentService.Domain.Repositories;
using MassTransit;
using EMS.EventBus;

namespace EMS.DepartmentService.Application.Commands;

public record AssignEmployeeToDepartmentCommand(Guid DepartmentId, Guid EmployeeId) : IRequest<bool>;

public class AssignEmployeeToDepartmentCommandHandler : IRequestHandler<AssignEmployeeToDepartmentCommand, bool>
{
    private readonly IDepartmentRepository _repository;
    private readonly IPublishEndpoint _publishEndpoint;

    public AssignEmployeeToDepartmentCommandHandler(IDepartmentRepository repository, IPublishEndpoint publishEndpoint)
    {
        _repository = repository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<bool> Handle(AssignEmployeeToDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await _repository.GetByIdAsync(request.DepartmentId);
        if (department == null) return false;

        department.AddEmployee(request.EmployeeId);
        await _repository.SaveChangesAsync();

        // Publish event for Employee Service to update its reference
        var assignEvent = new EmployeeAssignedToDepartmentEvent
        {
            EmployeeId = request.EmployeeId,
            DepartmentId = request.DepartmentId
        };
        await _publishEndpoint.Publish(assignEvent, cancellationToken);

        return true;
    }
}
