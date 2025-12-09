using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;

namespace TalentoPlus.Web.Controllers;

public class EmployeesController : Controller
{
    private readonly IEmployeeAppService _employeeService;

    public EmployeesController(IEmployeeAppService employeeService)
    {
        _employeeService = employeeService;
    }

    // Lista de empleados
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var employees = await _employeeService.GetAllAsync();
        return View(employees);
    }

    // Importar Excel - GET
    [HttpGet]
    public IActionResult Import()
    {
        return View();
    }

    // Importar Excel - POST
    [HttpPost]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError("", "Seleccione un archivo Excel.");
            return View();
        }

        using var stream = file.OpenReadStream();
        await _employeeService.ImportFromExcelAsync(stream);

        ViewBag.Message = "Importación completada correctamente.";
        return View();
    }
}