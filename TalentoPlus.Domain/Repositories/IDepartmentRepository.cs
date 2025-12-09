using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Repositories;

public interface IDepartmentRepository
{
    Task<List<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int id);
    Task<Department?> GetByNameAsync(string name);
    Task AddAsync(Department department);
    Task SaveChangesAsync();
}