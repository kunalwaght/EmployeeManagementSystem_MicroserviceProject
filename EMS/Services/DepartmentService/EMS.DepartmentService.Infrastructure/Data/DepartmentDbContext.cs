using EMS.DepartmentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using EMS.DepartmentService.Infrastructure.Data.Configurations;

namespace EMS.DepartmentService.Infrastructure.Data;

public class DepartmentDbContext : DbContext
{
    public DepartmentDbContext(DbContextOptions<DepartmentDbContext> options) : base(options) { }

    public DbSet<Department> Departments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
    }
}
