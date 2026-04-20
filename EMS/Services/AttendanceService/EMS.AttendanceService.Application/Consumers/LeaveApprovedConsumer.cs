using MassTransit;
using EMS.EventBus;
using EMS.AttendanceService.Domain.Entities;
using EMS.AttendanceService.Domain.Repositories;

namespace EMS.AttendanceService.Application.Consumers;

public class LeaveApprovedConsumer : IConsumer<LeaveApprovedEvent>
{
    private readonly IAttendanceRepository _repository;

    public LeaveApprovedConsumer(IAttendanceRepository repository)
    {
        _repository = repository;
    }

    public async Task Consume(ConsumeContext<LeaveApprovedEvent> context)
    {
        var message = context.Message;
        
        // Loop through the dates and mark them as Leave
        for (var date = message.StartDate.Date; date <= message.EndDate.Date; date = date.AddDays(1))
        {
            var record = await _repository.GetByEmployeeAndDateAsync(message.EmployeeId, date);
            
            if (record == null)
            {
                record = new AttendanceRecord(message.EmployeeId, date);
                await _repository.AddAsync(record);
            }

            record.MarkAsLeave();
        }

        await _repository.SaveChangesAsync();
    }
}
