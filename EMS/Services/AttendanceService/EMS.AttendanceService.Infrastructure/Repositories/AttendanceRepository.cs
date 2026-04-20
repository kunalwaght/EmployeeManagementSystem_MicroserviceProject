using EMS.AttendanceService.Domain.Entities;
using EMS.AttendanceService.Domain.Repositories;
using EMS.AttendanceService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EMS.AttendanceService.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly AttendanceDbContext _context;

    public AttendanceRepository(AttendanceDbContext context)
    {
        _context = context;
    }

    public async Task<AttendanceRecord?> GetByIdAsync(Guid id)
    {
        return await _context.AttendanceRecords.FindAsync(id);
    }

    public async Task<AttendanceRecord?> GetByEmployeeAndDateAsync(Guid employeeId, DateTime date)
    {
        return await _context.AttendanceRecords
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date.Date == date.Date);
    }

    public async Task<IEnumerable<AttendanceRecord>> GetReportAsync(Guid employeeId, int year, int month)
    {
        return await _context.AttendanceRecords
            .Where(a => a.EmployeeId == employeeId && a.Date.Year == year && a.Date.Month == month)
            .OrderBy(a => a.Date)
            .ToListAsync();
    }

    public async Task AddAsync(AttendanceRecord record)
    {
        await _context.AttendanceRecords.AddAsync(record);
    }

    public void Update(AttendanceRecord record)
    {
        _context.AttendanceRecords.Update(record);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
