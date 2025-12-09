// Entities/Employee.cs
namespace TalentoPlus.Domain.Entities;

public class Employee
{
    public int Id { get; private set; }

    public string Document { get; private set; } = default!;
    public string FullName { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string Position { get; private set; } = default!;
    public decimal Salary { get; private set; }
    public DateTime HireDate { get; private set; }

    public string Status { get; private set; } = "Active"; // Active/Inactive
    public string EducationLevel { get; private set; } = default!;
    public string ProfessionalProfile { get; private set; } = default!;
    public string Phone { get; private set; } = default!;
    public bool OnVacation { get; private set; }

    public int DepartmentId { get; private set; }

    private Employee() { }

    public Employee(
        string document,
        string fullName,
        string email,
        int departmentId)
    {
        if (string.IsNullOrWhiteSpace(document))
            throw new ArgumentException("Document is required", nameof(document));

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("FullName is required", nameof(fullName));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required", nameof(email));

        Document = document;
        FullName = fullName;
        Email = email;
        DepartmentId = departmentId;
        HireDate = DateTime.UtcNow;
        Status = "Active";
    }

    public void SetContact(string phone) => Phone = phone;
    public void SetJobInfo(string position, decimal salary)
    {
        if (salary < 0) throw new ArgumentException("Salary cannot be negative", nameof(salary));
        Position = position;
        Salary = salary;
    }

    public void SetEducation(string educationLevel, string profile)
    {
        EducationLevel = educationLevel;
        ProfessionalProfile = profile;
    }

    public void SetVacation(bool onVacation) => OnVacation = onVacation;
    public void Deactivate() => Status = "Inactive";
}
