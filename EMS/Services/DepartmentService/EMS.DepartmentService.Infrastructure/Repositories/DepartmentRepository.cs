using EMS.DepartmentService.Domain.Entities;
using EMS.DepartmentService.Domain.Repositories;
using EMS.DepartmentService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EMS.DepartmentService.Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly DepartmentDbContext _context;

    public DepartmentRepository(DepartmentDbContext context)
    {
        _context = context;
    }

    public async Task<Department?> GetByIdAsync(Guid id)
    {
        return await _context.Departments.FindAsync(id);
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        return await _context.Departments.ToListAsync();
    }

    public async Task AddAsync(Department department)
    {
        await _context.Departments.AddAsync(department);
    }

    public void Update(Department department)
    {
        _context.Departments.Update(department);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
