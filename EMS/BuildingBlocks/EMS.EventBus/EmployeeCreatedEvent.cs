namespace EMS.EventBus;

public interface IEvent
{
    Guid Id { get; }
    DateTime CreationDate { get; }
}

public class EmployeeCreatedEvent : IEvent
{
    public Guid Id { get; private set; }
    public DateTime CreationDate { get; private set; }

    public Guid EmployeeId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public EmployeeCreatedEvent()
    {
        Id = Guid.NewGuid();
        CreationDate = DateTime.UtcNow;
    }
}
