using EMS.EmployeeService.Domain.Enums;

namespace EMS.EmployeeService.Domain.Entities;

public class Employee
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }
    public string Address { get; private set; }
    public string JobTitle { get; private set; }
    public EmploymentStatus Status { get; private set; }
    public Guid? DepartmentId { get; private set; }

    // Navigation property if we were in the same db for Department, but here we just store the ID
    // as Departments are managed by another microservice.

    protected Employee() { } // For EF Core

    public Employee(string firstName, string lastName, string email, string phone, string address, string jobTitle)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Address = address;
        JobTitle = jobTitle;
        Status = EmploymentStatus.Onboarding;
    }

    public void UpdateDetails(string firstName, string lastName, string email, string phone, string address, string jobTitle)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Address = address;
        JobTitle = jobTitle;
    }

    public void MarkAsTerminated()
    {
        Status = EmploymentStatus.Terminated;
    }

    public void AssignToDepartment(Guid departmentId)
    {
        DepartmentId = departmentId;
    }
}
