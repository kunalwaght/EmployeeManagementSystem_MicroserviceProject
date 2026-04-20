using EMS.AttendanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using EMS.AttendanceService.Infrastructure.Data.Configurations;

namespace EMS.AttendanceService.Infrastructure.Data;

public class AttendanceDbContext : DbContext
{
    public AttendanceDbContext(DbContextOptions<AttendanceDbContext> options) : base(options) { }

    public DbSet<AttendanceRecord> AttendanceRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new AttendanceConfiguration());
    }
}
