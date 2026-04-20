using MediatR;
using EMS.LeaveManagementService.Application.DTOs;
using EMS.LeaveManagementService.Domain.Repositories;

namespace EMS.LeaveManagementService.Application.Queries;

public record GetEmployeeLeaveRequestsQuery(Guid EmployeeId) : IRequest<IEnumerable<LeaveRequestDto>>;

public class GetEmployeeLeaveRequestsQueryHandler : IRequestHandler<GetEmployeeLeaveRequestsQuery, IEnumerable<LeaveRequestDto>>
{
    private readonly ILeaveRequestRepository _repository;

    public GetEmployeeLeaveRequestsQueryHandler(ILeaveRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<LeaveRequestDto>> Handle(GetEmployeeLeaveRequestsQuery request, CancellationToken cancellationToken)
    {
        var requests = await _repository.GetByEmployeeIdAsync(request.EmployeeId);
        
        return requests.Select(r => new LeaveRequestDto
        {
            Id = r.Id,
            EmployeeId = r.EmployeeId,
            Type = r.Type.ToString(),
            StartDate = r.StartDate,
            EndDate = r.EndDate,
            Status = r.Status.ToString(),
            Reason = r.Reason
        });
    }
}
