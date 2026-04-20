using EMS.LeaveManagementService.Domain.Entities;

namespace EMS.LeaveManagementService.Domain.Repositories;

public interface ILeaveRequestRepository
{
    Task<LeaveRequest?> GetByIdAsync(Guid id);
    Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(Guid employeeId);
    Task AddAsync(LeaveRequest request);
    void Update(LeaveRequest request);
    Task SaveChangesAsync();
}
