using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Repositories;

namespace TalentoPlus.Application.Services;

public class AuthAppService : IAuthAppService
{
    private readonly IEmployeeRepository _employeeRepo;
    private readonly IDepartmentRepository _departmentRepo;
    private readonly IUserAccountService _userAccountService;
    private readonly IEmailSender _emailSender;

    public AuthAppService(
        IEmployeeRepository employeeRepo,
        IDepartmentRepository departmentRepo,
        IUserAccountService userAccountService,
        IEmailSender emailSender)
    {
        _employeeRepo = employeeRepo;
        _departmentRepo = departmentRepo;
        _userAccountService = userAccountService;
        _emailSender = emailSender;
    }

    public async Task RegisterEmployeeAsync(RegisterEmployeeRequest request)
    {
        var dept = await _departmentRepo.GetByIdAsync(request.DepartmentId)
                   ?? throw new Exception("Invalid department");

        var employee = new Employee(request.Document, request.FullName, request.Email, dept.Id);
        employee.SetContact(request.Phone);

        await _employeeRepo.AddAsync(employee);
        await _employeeRepo.SaveChangesAsync();

        await _userAccountService.CreateEmployeeUserAsync(request.Email, request.Password);

        await _emailSender.SendAsync(
            request.Email,
            "Bienvenido a TalentoPlus",
            "Tu registro fue exitoso..."
        );
    }

    public Task<string> LoginAsync(string email, string password)
        => _userAccountService.GenerateJwtTokenAsync(email); // versión ultra simple
}