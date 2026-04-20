using EMS.PayrollService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMS.PayrollService.Infrastructure.Data.Configurations;

public class SalaryProfileConfiguration : IEntityTypeConfiguration<SalaryProfile>
{
    public void Configure(EntityTypeBuilder<SalaryProfile> builder)
    {
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.BaseSalary).HasColumnType("decimal(18,2)");
    }
}

public class PayslipConfiguration : IEntityTypeConfiguration<Payslip>
{
    public void Configure(EntityTypeBuilder<Payslip> builder)
    {
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.BaseSalary).HasColumnType("decimal(18,2)");
        builder.Property(p => p.Deductions).HasColumnType("decimal(18,2)");
        builder.Property(p => p.NetSalary).HasColumnType("decimal(18,2)");
    }
}
