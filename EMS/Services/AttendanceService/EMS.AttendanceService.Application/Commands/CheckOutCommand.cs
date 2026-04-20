using MediatR;
using EMS.AttendanceService.Domain.Repositories;

namespace EMS.AttendanceService.Application.Commands;

public record CheckOutCommand(Guid EmployeeId, DateTime Time) : IRequest<bool>;

public class CheckOutCommandHandler : IRequestHandler<CheckOutCommand, bool>
{
    private readonly IAttendanceRepository _repository;

    public CheckOutCommandHandler(IAttendanceRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(CheckOutCommand request, CancellationToken cancellationToken)
    {
        var record = await _repository.GetByEmployeeAndDateAsync(request.EmployeeId, request.Time.Date);
        
        if (record == null) return false;

        record.CheckOut(request.Time);
        await _repository.SaveChangesAsync();
        
        return true;
    }
}
