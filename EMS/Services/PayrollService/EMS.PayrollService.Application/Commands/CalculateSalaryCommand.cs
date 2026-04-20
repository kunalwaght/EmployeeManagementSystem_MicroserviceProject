using MediatR;
using EMS.PayrollService.Domain.Entities;
using EMS.PayrollService.Domain.Repositories;

namespace EMS.PayrollService.Application.Commands;

public record CalculateSalaryCommand(Guid EmployeeId, int Month, int Year) : IRequest<Guid>;

public class CalculateSalaryCommandHandler : IRequestHandler<CalculateSalaryCommand, Guid>
{
    private readonly IPayrollRepository _repository;

    public CalculateSalaryCommandHandler(IPayrollRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CalculateSalaryCommand request, CancellationToken cancellationToken)
    {
        var profile = await _repository.GetSalaryProfileAsync(request.EmployeeId);
        if (profile == null) throw new InvalidOperationException("Salary profile not found");

        // In a real app, this would fetch from Attendance Service via API or replicated DB
        // For simplicity, we just assume 0 deductions
        decimal deductions = 0;

        var payslip = new Payslip(request.EmployeeId, request.Month, request.Year, profile.BaseSalary, deductions);
        
        await _repository.AddPayslipAsync(payslip);
        await _repository.SaveChangesAsync();
        
        return payslip.Id;
    }
}
