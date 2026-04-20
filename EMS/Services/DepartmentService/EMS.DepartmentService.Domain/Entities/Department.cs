namespace EMS.DepartmentService.Domain.Entities;

public class Department
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public Guid? ManagerId { get; private set; }
    public decimal Budget { get; private set; }

    // Using a list of Guid to track employees assigned to this department
    private readonly List<Guid> _employeeIds = new();
    public IReadOnlyCollection<Guid> EmployeeIds => _employeeIds.AsReadOnly();

    protected Department() { }

    public Department(string name, string description, decimal budget)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Budget = budget;
    }

    public void AssignManager(Guid managerId)
    {
        ManagerId = managerId;
    }

    public void AddEmployee(Guid employeeId)
    {
        if (!_employeeIds.Contains(employeeId))
        {
            _employeeIds.Add(employeeId);
        }
    }
}
