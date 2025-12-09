namespace TalentoPlus.Application.DTOs;

public class EmployeeDto
{
    public int Id { get; set; }
    public string Document { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string DepartmentName { get; set; } = default!;
    public string Position { get; set; } = default!;
    public decimal Salary { get; set; }
    public bool OnVacation { get; set; }
    public string Status { get; set; } = default!;
}