using EMS.DepartmentService.Domain.Entities;

namespace EMS.DepartmentService.Domain.Repositories;

public interface IDepartmentRepository
{
    Task<Department?> GetByIdAsync(Guid id);
    Task<IEnumerable<Department>> GetAllAsync();
    Task AddAsync(Department department);
    void Update(Department department);
    Task SaveChangesAsync();
}
