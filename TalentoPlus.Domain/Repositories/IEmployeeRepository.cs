using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Repositories;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee?> GetByDocumentAsync(string document);
    Task<Employee?> GetByEmailAsync(string email);
    Task<List<Employee>> GetAllAsync();
    Task AddAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task SaveChangesAsync();
}