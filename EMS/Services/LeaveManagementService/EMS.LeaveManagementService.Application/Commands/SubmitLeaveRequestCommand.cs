using MediatR;
using EMS.LeaveManagementService.Domain.Entities;
using EMS.LeaveManagementService.Domain.Enums;
using EMS.LeaveManagementService.Domain.Repositories;

namespace EMS.LeaveManagementService.Application.Commands;

public record SubmitLeaveRequestCommand(Guid EmployeeId, LeaveType Type, DateTime StartDate, DateTime EndDate, string Reason) : IRequest<Guid>;

public class SubmitLeaveRequestCommandHandler : IRequestHandler<SubmitLeaveRequestCommand, Guid>
{
    private readonly ILeaveRequestRepository _repository;

    public SubmitLeaveRequestCommandHandler(ILeaveRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(SubmitLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leaveRequest = new LeaveRequest(request.EmployeeId, request.Type, request.StartDate, request.EndDate, request.Reason);
        await _repository.AddAsync(leaveRequest);
        await _repository.SaveChangesAsync();
        
        return leaveRequest.Id;
    }
}
