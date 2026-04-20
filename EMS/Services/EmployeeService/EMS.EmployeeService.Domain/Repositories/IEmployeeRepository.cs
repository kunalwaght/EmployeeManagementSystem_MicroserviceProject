using EMS.EmployeeService.Domain.Entities;

namespace EMS.EmployeeService.Domain.Repositories;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(Guid id);
    Task<IEnumerable<Employee>> GetAllAsync();
    Task AddAsync(Employee employee);
    void Update(Employee employee);
    Task SaveChangesAsync();
}
