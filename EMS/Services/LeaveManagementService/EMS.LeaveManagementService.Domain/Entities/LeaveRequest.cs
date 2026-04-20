using EMS.LeaveManagementService.Domain.Enums;

namespace EMS.LeaveManagementService.Domain.Entities;

public class LeaveRequest
{
    public Guid Id { get; private set; }
    public Guid EmployeeId { get; private set; }
    public LeaveType Type { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public LeaveStatus Status { get; private set; }
    public string Reason { get; private set; }

    protected LeaveRequest() { }

    public LeaveRequest(Guid employeeId, LeaveType type, DateTime startDate, DateTime endDate, string reason)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        Type = type;
        StartDate = startDate.Date;
        EndDate = endDate.Date;
        Reason = reason;
        Status = LeaveStatus.Pending;

        if (EndDate < StartDate)
            throw new ArgumentException("End date must be after or equal to Start date");
    }

    public void Approve()
    {
        Status = LeaveStatus.Approved;
    }

    public void Reject()
    {
        Status = LeaveStatus.Rejected;
    }
}
