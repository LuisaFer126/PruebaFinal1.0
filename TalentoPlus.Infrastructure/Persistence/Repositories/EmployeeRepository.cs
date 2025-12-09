using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Repositories;

namespace TalentoPlus.Infrastructure.Persistence.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public EmployeeRepository(ApplicationDbContext context)
        => _context = context;

    public Task<Employee?> GetByIdAsync(int id)
        => _context.Employees.FindAsync(id).AsTask();

    public Task<Employee?> GetByDocumentAsync(string document)
        => _context.Employees.FirstOrDefaultAsync(e => e.Document == document);

    public Task<Employee?> GetByEmailAsync(string email)
        => _context.Employees.FirstOrDefaultAsync(e => e.Email == email);

    public Task<List<Employee>> GetAllAsync()
        => _context.Employees.ToListAsync();

    public async Task AddAsync(Employee employee)
        => await _context.Employees.AddAsync(employee);

    public Task UpdateAsync(Employee employee)
    {
        _context.Employees.Update(employee);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
        => _context.SaveChangesAsync();
}
