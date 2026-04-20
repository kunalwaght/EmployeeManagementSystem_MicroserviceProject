using EMS.AttendanceService.Domain.Enums;

namespace EMS.AttendanceService.Domain.Entities;

public class AttendanceRecord
{
    public Guid Id { get; private set; }
    public Guid EmployeeId { get; private set; }
    public DateTime Date { get; private set; }
    public DateTime? CheckInTime { get; private set; }
    public DateTime? CheckOutTime { get; private set; }
    public AttendanceStatus Status { get; private set; }
    public decimal TotalHoursWorked { get; private set; }

    protected AttendanceRecord() { } // For EF Core

    public AttendanceRecord(Guid employeeId, DateTime date, AttendanceStatus status = AttendanceStatus.Absent)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        Date = date.Date; // Store only the date part ideally
        Status = status;
        TotalHoursWorked = 0;
    }

    public void CheckIn(DateTime checkInTime)
    {
        if (CheckInTime == null)
        {
            CheckInTime = checkInTime;
            Status = AttendanceStatus.Present;
        }
    }

    public void CheckOut(DateTime checkOutTime)
    {
        if (CheckInTime != null && CheckOutTime == null)
        {
            CheckOutTime = checkOutTime;
            TotalHoursWorked = (decimal)(checkOutTime - CheckInTime.Value).TotalHours;
        }
    }

    public void MarkAsLeave()
    {
        Status = AttendanceStatus.OnLeave;
        TotalHoursWorked = 0;
    }
}
