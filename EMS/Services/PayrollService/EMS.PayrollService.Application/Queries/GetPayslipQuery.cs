using MediatR;
using EMS.PayrollService.Application.DTOs;
using EMS.PayrollService.Domain.Repositories;

namespace EMS.PayrollService.Application.Queries;

public record GetPayslipQuery(Guid EmployeeId, int Month, int Year) : IRequest<PayslipDto?>;

public class GetPayslipQueryHandler : IRequestHandler<GetPayslipQuery, PayslipDto?>
{
    private readonly IPayrollRepository _repository;

    public GetPayslipQueryHandler(IPayrollRepository repository)
    {
        _repository = repository;
    }

    public async Task<PayslipDto?> Handle(GetPayslipQuery request, CancellationToken cancellationToken)
    {
        var payslip = await _repository.GetPayslipAsync(request.EmployeeId, request.Month, request.Year);
        if (payslip == null) return null;
        
        return new PayslipDto
        {
            Id = payslip.Id,
            EmployeeId = payslip.EmployeeId,
            Month = payslip.Month,
            Year = payslip.Year,
            BaseSalary = payslip.BaseSalary,
            Deductions = payslip.Deductions,
            NetSalary = payslip.NetSalary,
            DateGenerated = payslip.DateGenerated
        };
    }
}
