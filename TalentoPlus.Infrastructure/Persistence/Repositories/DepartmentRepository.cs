
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Repositories;
using TalentoPlus.Infrastructure.Persistence;

namespace TalentoPlus.Infrastructure.Persistence.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly ApplicationDbContext _context;

    public DepartmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Department>> GetAllAsync()
        => _context.Departments.ToListAsync();

    public Task<Department?> GetByIdAsync(int id)
        => _context.Departments.FindAsync(id).AsTask();

    public Task<Department?> GetByNameAsync(string name)
        => _context.Departments
            .FirstOrDefaultAsync(d => d.Name == name);

    public async Task AddAsync(Department department)
        => await _context.Departments.AddAsync(department);

    public Task SaveChangesAsync()
        => _context.SaveChangesAsync();
}
