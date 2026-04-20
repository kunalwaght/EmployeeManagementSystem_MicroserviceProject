using EMS.EmployeeService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using EMS.EmployeeService.Infrastructure.Data.Configurations;

namespace EMS.EmployeeService.Infrastructure.Data;

public class EmployeeDbContext : DbContext
{
    public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options) { }

    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
    }
}
