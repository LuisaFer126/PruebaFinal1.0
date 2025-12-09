namespace TalentoPlus.Domain.Entities;

public class Department
{
    public int Id { get; private set; }
    public string Name { get; private set; } = default!;

    // Navegación opcional si quieres, pero sin EF aquí
    private readonly List<Employee> _employees = new();
    public IReadOnlyCollection<Employee> Employees => _employees.AsReadOnly();

    private Department() { } // EF-friendly, aunque aquí no usemos EF directamente

    public Department(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Department name is required", nameof(name));

        Name = name;
    }
}