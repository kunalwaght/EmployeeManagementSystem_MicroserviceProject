namespace EMS.PayrollService.Domain.Entities;

public class SalaryProfile
{
    public Guid Id { get; private set; }
    public Guid EmployeeId { get; private set; }
    public decimal BaseSalary { get; private set; }

    protected SalaryProfile() { }

    public SalaryProfile(Guid employeeId, decimal defaultBaseSalary = 5000m)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        BaseSalary = defaultBaseSalary; // Arbitrary default for the basic demo
    }

    public void UpdateBaseSalary(decimal newSalary)
    {
        if (newSalary < 0) throw new ArgumentException("Salary cannot be negative");
        BaseSalary = newSalary;
    }
}
