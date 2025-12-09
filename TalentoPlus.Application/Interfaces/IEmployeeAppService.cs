using TalentoPlus.Application.DTOs;

namespace TalentoPlus.Application.Interfaces;

public interface IEmployeeAppService
{
    Task<List<EmployeeDto>> GetAllAsync();
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(EmployeeDto dto);
    Task UpdateAsync(int id, EmployeeDto dto);
    Task ImportFromExcelAsync(Stream excelStream);
    Task<byte[]> GenerateCvPdfAsync(int employeeId);
}