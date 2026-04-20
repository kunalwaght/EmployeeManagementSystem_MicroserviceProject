namespace EMS.EventBus;

public class LeaveApprovedEvent : IEvent
{
    public Guid Id { get; private set; }
    public DateTime CreationDate { get; private set; }

    public Guid EmployeeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public LeaveApprovedEvent()
    {
        Id = Guid.NewGuid();
        CreationDate = DateTime.UtcNow;
    }
}
