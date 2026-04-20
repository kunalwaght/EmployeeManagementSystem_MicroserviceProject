using EMS.LeaveManagementService.Domain.Entities;
using EMS.LeaveManagementService.Domain.Repositories;
using EMS.LeaveManagementService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EMS.LeaveManagementService.Infrastructure.Repositories;

public class LeaveRequestRepository : ILeaveRequestRepository
{
    private readonly LeaveManagementDbContext _context;

    public LeaveRequestRepository(LeaveManagementDbContext context)
    {
        _context = context;
    }

    public async Task<LeaveRequest?> GetByIdAsync(Guid id)
    {
        return await _context.LeaveRequests.FindAsync(id);
    }

    public async Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(Guid employeeId)
    {
        return await _context.LeaveRequests
            .Where(l => l.EmployeeId == employeeId)
            .OrderByDescending(l => l.StartDate)
            .ToListAsync();
    }

    public async Task AddAsync(LeaveRequest request)
    {
        await _context.LeaveRequests.AddAsync(request);
    }

    public void Update(LeaveRequest request)
    {
        _context.LeaveRequests.Update(request);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
