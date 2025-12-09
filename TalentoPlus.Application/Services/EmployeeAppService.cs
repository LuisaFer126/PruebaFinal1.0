
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Repositories;

namespace TalentoPlus.Application.Services;

public class EmployeeAppService : IEmployeeAppService
{
    private readonly IEmployeeRepository _employeeRepo;
    private readonly IDepartmentRepository _departmentRepo;
    private readonly ICvPdfGenerator _cvPdfGenerator;
    private readonly IExcelEmployeeImporter _excelImporter;

    public EmployeeAppService(
        IEmployeeRepository employeeRepo,
        IDepartmentRepository departmentRepo,
        ICvPdfGenerator cvPdfGenerator,
        IExcelEmployeeImporter excelImporter)
    {
        _employeeRepo = employeeRepo;
        _departmentRepo = departmentRepo;
        _cvPdfGenerator = cvPdfGenerator;
        _excelImporter = excelImporter;
    }

    public async Task<List<EmployeeDto>> GetAllAsync()
    {
        var employees = await _employeeRepo.GetAllAsync();

        return employees.Select(e => new EmployeeDto
        {
            Id = e.Id,
            Document = e.Document,
            FullName = e.FullName,
            Email = e.Email,
            DepartmentName = "", // se llena en infra o con include si quieres
            Position = e.Position,
            Salary = e.Salary,
            OnVacation = e.OnVacation,
            Status = e.Status
        }).ToList();
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var e = await _employeeRepo.GetByIdAsync(id);
        if (e == null) return null;

        return new EmployeeDto
        {
            Id = e.Id,
            Document = e.Document,
            FullName = e.FullName,
            Email = e.Email,
            Position = e.Position,
            Salary = e.Salary,
            OnVacation = e.OnVacation,
            Status = e.Status
        };
    }

    public async Task<int> CreateAsync(EmployeeDto dto)
    {
        var employee = new Employee(
            dto.Document,
            dto.FullName,
            dto.Email,
            departmentId: 1 // deberías mapear bien el departamento
        );

        employee.SetJobInfo(dto.Position, dto.Salary);

        await _employeeRepo.AddAsync(employee);
        await _employeeRepo.SaveChangesAsync();

        return employee.Id;
    }

    public async Task UpdateAsync(int id, EmployeeDto dto)
    {
        var e = await _employeeRepo.GetByIdAsync(id);
        if (e == null) throw new Exception("Employee not found");

        e.SetJobInfo(dto.Position, dto.Salary);
        e.SetVacation(dto.OnVacation);

        await _employeeRepo.UpdateAsync(e);
        await _employeeRepo.SaveChangesAsync();
    }

    public async Task ImportFromExcelAsync(Stream excelStream)
    {
        var rows = await _excelImporter.ParseAsync(excelStream);

        foreach (var row in rows)
        {
            var dept = await _departmentRepo.GetByNameAsync(row.DepartmentName)
                ?? new Department(row.DepartmentName);

            if (dept.Id == 0)
                await _departmentRepo.AddAsync(dept);

            var employee = await _employeeRepo.GetByDocumentAsync(row.Document);
            if (employee == null)
            {
                employee = new Employee(row.Document, row.FullName, row.Email, dept.Id);
                await _employeeRepo.AddAsync(employee);
            }
            else
            {
                // actualizar datos
            }
        }

        await _departmentRepo.SaveChangesAsync();
        await _employeeRepo.SaveChangesAsync();
    }

    public async Task<byte[]> GenerateCvPdfAsync(int employeeId)
    {
        var e = await _employeeRepo.GetByIdAsync(employeeId);
        if (e == null) throw new Exception("Employee not found");
        return _cvPdfGenerator.Generate(e);
    }
}
