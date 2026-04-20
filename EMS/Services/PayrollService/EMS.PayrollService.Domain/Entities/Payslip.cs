namespace EMS.PayrollService.Domain.Entities;

public class Payslip
{
    public Guid Id { get; private set; }
    public Guid EmployeeId { get; private set; }
    public int Month { get; private set; }
    public int Year { get; private set; }
    public decimal BaseSalary { get; private set; }
    public decimal Deductions { get; private set; }
    public decimal NetSalary { get; private set; }
    public DateTime DateGenerated { get; private set; }

    protected Payslip() { }

    public Payslip(Guid employeeId, int month, int year, decimal baseSalary, decimal deductions)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        Month = month;
        Year = year;
        BaseSalary = baseSalary;
        Deductions = deductions;
        NetSalary = baseSalary - deductions;
        DateGenerated = DateTime.UtcNow;
    }
}
