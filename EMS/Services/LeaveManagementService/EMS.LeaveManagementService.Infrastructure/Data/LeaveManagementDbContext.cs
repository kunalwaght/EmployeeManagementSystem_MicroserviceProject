using EMS.LeaveManagementService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using EMS.LeaveManagementService.Infrastructure.Data.Configurations;

namespace EMS.LeaveManagementService.Infrastructure.Data;

public class LeaveManagementDbContext : DbContext
{
    public LeaveManagementDbContext(DbContextOptions<LeaveManagementDbContext> options) : base(options) { }

    public DbSet<LeaveRequest> LeaveRequests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new LeaveRequestConfiguration());
    }
}
