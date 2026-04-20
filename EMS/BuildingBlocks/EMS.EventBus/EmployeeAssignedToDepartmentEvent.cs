namespace EMS.EventBus;

public class EmployeeAssignedToDepartmentEvent : IEvent
{
    public Guid Id { get; private set; }
    public DateTime CreationDate { get; private set; }

    public Guid EmployeeId { get; set; }
    public Guid DepartmentId { get; set; }

    public EmployeeAssignedToDepartmentEvent()
    {
        Id = Guid.NewGuid();
        CreationDate = DateTime.UtcNow;
    }
}
