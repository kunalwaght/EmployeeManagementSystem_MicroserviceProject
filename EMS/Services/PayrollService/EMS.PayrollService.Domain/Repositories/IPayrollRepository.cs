using EMS.PayrollService.Domain.Entities;

namespace EMS.PayrollService.Domain.Repositories;

public interface IPayrollRepository
{
    Task<SalaryProfile?> GetSalaryProfileAsync(Guid employeeId);
    Task AddSalaryProfileAsync(SalaryProfile profile);
    
    Task<Payslip?> GetPayslipAsync(Guid employeeId, int month, int year);
    Task AddPayslipAsync(Payslip payslip);
    
    Task SaveChangesAsync();
}
