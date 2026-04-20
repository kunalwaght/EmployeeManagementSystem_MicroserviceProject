using EMS.AttendanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMS.AttendanceService.Infrastructure.Data.Configurations;

public class AttendanceConfiguration : IEntityTypeConfiguration<AttendanceRecord>
{
    public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
    {
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.TotalHoursWorked).HasColumnType("decimal(5,2)");
    }
}
