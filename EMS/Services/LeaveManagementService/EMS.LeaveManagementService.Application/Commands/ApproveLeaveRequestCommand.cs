using MediatR;
using EMS.LeaveManagementService.Domain.Repositories;
using MassTransit;
using EMS.EventBus;

namespace EMS.LeaveManagementService.Application.Commands;

public record ApproveLeaveRequestCommand(Guid RequestId) : IRequest<bool>;

public class ApproveLeaveRequestCommandHandler : IRequestHandler<ApproveLeaveRequestCommand, bool>
{
    private readonly ILeaveRequestRepository _repository;
    private readonly IPublishEndpoint _publishEndpoint;

    public ApproveLeaveRequestCommandHandler(ILeaveRequestRepository repository, IPublishEndpoint publishEndpoint)
    {
        _repository = repository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<bool> Handle(ApproveLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leaveRequest = await _repository.GetByIdAsync(request.RequestId);
        if (leaveRequest == null) return false;

        leaveRequest.Approve();
        await _repository.SaveChangesAsync();

        // Publish event for Attendance Service to consume
        var leaveApprovedEvent = new LeaveApprovedEvent
        {
            EmployeeId = leaveRequest.EmployeeId,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate
        };
        await _publishEndpoint.Publish(leaveApprovedEvent, cancellationToken);

        return true;
    }
}
