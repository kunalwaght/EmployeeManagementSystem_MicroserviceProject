using EMS.AttendanceService.Domain.Entities;

namespace EMS.AttendanceService.Domain.Repositories;

public interface IAttendanceRepository
{
    Task<AttendanceRecord?> GetByIdAsync(Guid id);
    Task<AttendanceRecord?> GetByEmployeeAndDateAsync(Guid employeeId, DateTime date);
    Task<IEnumerable<AttendanceRecord>> GetReportAsync(Guid employeeId, int year, int month);
    Task AddAsync(AttendanceRecord record);
    void Update(AttendanceRecord record);
    Task SaveChangesAsync();
}
