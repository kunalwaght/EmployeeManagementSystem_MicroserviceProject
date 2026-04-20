using MassTransit;
using EMS.EventBus;
using EMS.AttendanceService.Domain.Entities;
using EMS.AttendanceService.Domain.Repositories;

namespace EMS.AttendanceService.Application.Consumers;

public class EmployeeCreatedConsumer : IConsumer<EmployeeCreatedEvent>
{
    private readonly IAttendanceRepository _repository;

    public EmployeeCreatedConsumer(IAttendanceRepository repository)
    {
        _repository = repository;
    }

    public async Task Consume(ConsumeContext<EmployeeCreatedEvent> context)
    {
        var message = context.Message;
        
        // Initialize an attendance record for their first day (today)
        // In a real app, this might just initialize an Employee profile in the local DB.
        var todayRecord = new AttendanceRecord(message.EmployeeId, message.CreationDate);
        
        var existing = await _repository.GetByEmployeeAndDateAsync(message.EmployeeId, message.CreationDate.Date);
        if (existing == null)
        {
            await _repository.AddAsync(todayRecord);
            await _repository.SaveChangesAsync();
        }
    }
}
