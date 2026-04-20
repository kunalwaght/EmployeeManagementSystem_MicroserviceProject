using EMS.PayrollService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using EMS.PayrollService.Infrastructure.Data.Configurations;

namespace EMS.PayrollService.Infrastructure.Data;

public class PayrollDbContext : DbContext
{
    public PayrollDbContext(DbContextOptions<PayrollDbContext> options) : base(options) { }

    public DbSet<SalaryProfile> SalaryProfiles { get; set; }
    public DbSet<Payslip> Payslips { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new SalaryProfileConfiguration());
        modelBuilder.ApplyConfiguration(new PayslipConfiguration());
    }
}
