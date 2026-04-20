using EMS.PayrollService.Domain.Entities;
using EMS.PayrollService.Domain.Repositories;
using EMS.PayrollService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EMS.PayrollService.Infrastructure.Repositories;

public class PayrollRepository : IPayrollRepository
{
    private readonly PayrollDbContext _context;

    public PayrollRepository(PayrollDbContext context)
    {
        _context = context;
    }

    public async Task<SalaryProfile?> GetSalaryProfileAsync(Guid employeeId)
    {
        return await _context.SalaryProfiles.FirstOrDefaultAsync(s => s.EmployeeId == employeeId);
    }

    public async Task AddSalaryProfileAsync(SalaryProfile profile)
    {
        await _context.SalaryProfiles.AddAsync(profile);
    }

    public async Task<Payslip?> GetPayslipAsync(Guid employeeId, int month, int year)
    {
        return await _context.Payslips
            .FirstOrDefaultAsync(p => p.EmployeeId == employeeId && p.Month == month && p.Year == year);
    }

    public async Task AddPayslipAsync(Payslip payslip)
    {
        await _context.Payslips.AddAsync(payslip);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
