namespace TalentoPlus.Application.DTOs;

public class RegisterEmployeeRequest
{
    public string Document { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public int DepartmentId { get; set; }
    public string Password { get; set; } = default!;
}