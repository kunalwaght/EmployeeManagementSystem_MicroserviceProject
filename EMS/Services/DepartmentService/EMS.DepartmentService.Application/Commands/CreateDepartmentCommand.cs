using MediatR;
using EMS.DepartmentService.Domain.Entities;
using EMS.DepartmentService.Domain.Repositories;

namespace EMS.DepartmentService.Application.Commands;

public record CreateDepartmentCommand(string Name, string Description, decimal Budget) : IRequest<Guid>;

public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Guid>
{
    private readonly IDepartmentRepository _repository;

    public CreateDepartmentCommandHandler(IDepartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = new Department(request.Name, request.Description, request.Budget);
        await _repository.AddAsync(department);
        await _repository.SaveChangesAsync();
        
        return department.Id;
    }
}
