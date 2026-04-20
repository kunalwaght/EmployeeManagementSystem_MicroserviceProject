using MassTransit;
using EMS.EventBus;
using EMS.PayrollService.Domain.Entities;
using EMS.PayrollService.Domain.Repositories;

namespace EMS.PayrollService.Application.Consumers;

public class EmployeeCreatedConsumer : IConsumer<EmployeeCreatedEvent>
{
    private readonly IPayrollRepository _repository;

    public EmployeeCreatedConsumer(IPayrollRepository repository)
    {
        _repository = repository;
    }

    public async Task Consume(ConsumeContext<EmployeeCreatedEvent> context)
    {
        var message = context.Message;
        
        var profile = await _repository.GetSalaryProfileAsync(message.EmployeeId);
        if (profile == null)
        {
            profile = new SalaryProfile(message.EmployeeId, 5000m); // Default setup
            await _repository.AddSalaryProfileAsync(profile);
            await _repository.SaveChangesAsync();
        }
    }
}
