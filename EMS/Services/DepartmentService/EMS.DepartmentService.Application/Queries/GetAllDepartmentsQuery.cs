using MediatR;
using EMS.DepartmentService.Application.DTOs;
using EMS.DepartmentService.Domain.Repositories;

namespace EMS.DepartmentService.Application.Queries;

public record GetAllDepartmentsQuery : IRequest<IEnumerable<DepartmentDto>>;

public class GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQuery, IEnumerable<DepartmentDto>>
{
    private readonly IDepartmentRepository _repository;

    public GetAllDepartmentsQueryHandler(IDepartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DepartmentDto>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var departments = await _repository.GetAllAsync();
        
        return departments.Select(d => new DepartmentDto
        {
            Id = d.Id,
            Name = d.Name,
            Description = d.Description,
            ManagerId = d.ManagerId,
            Budget = d.Budget
        });
    }
}
