using MediatR;
using EMS.AttendanceService.Domain.Entities;
using EMS.AttendanceService.Domain.Repositories;

namespace EMS.AttendanceService.Application.Commands;

public record CheckInCommand(Guid EmployeeId, DateTime Time) : IRequest<bool>;

public class CheckInCommandHandler : IRequestHandler<CheckInCommand, bool>
{
    private readonly IAttendanceRepository _repository;

    public CheckInCommandHandler(IAttendanceRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(CheckInCommand request, CancellationToken cancellationToken)
    {
        var record = await _repository.GetByEmployeeAndDateAsync(request.EmployeeId, request.Time.Date);
        
        if (record == null)
        {
            // First time seeing this employee today
            record = new AttendanceRecord(request.EmployeeId, request.Time.Date);
            await _repository.AddAsync(record);
        }

        record.CheckIn(request.Time);
        await _repository.SaveChangesAsync();
        
        return true;
    }
}
