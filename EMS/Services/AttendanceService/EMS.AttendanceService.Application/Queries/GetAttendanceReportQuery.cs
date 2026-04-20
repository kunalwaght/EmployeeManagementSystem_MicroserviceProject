using MediatR;
using EMS.AttendanceService.Application.DTOs;
using EMS.AttendanceService.Domain.Repositories;

namespace EMS.AttendanceService.Application.Queries;

public record GetAttendanceReportQuery(Guid EmployeeId, int Year, int Month) : IRequest<IEnumerable<AttendanceDto>>;

public class GetAttendanceReportQueryHandler : IRequestHandler<GetAttendanceReportQuery, IEnumerable<AttendanceDto>>
{
    private readonly IAttendanceRepository _repository;

    public GetAttendanceReportQueryHandler(IAttendanceRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AttendanceDto>> Handle(GetAttendanceReportQuery request, CancellationToken cancellationToken)
    {
        var records = await _repository.GetReportAsync(request.EmployeeId, request.Year, request.Month);
        
        return records.Select(r => new AttendanceDto
        {
            Id = r.Id,
            EmployeeId = r.EmployeeId,
            Date = r.Date,
            CheckInTime = r.CheckInTime,
            CheckOutTime = r.CheckOutTime,
            Status = r.Status.ToString(),
            TotalHoursWorked = r.TotalHoursWorked
        });
    }
}
