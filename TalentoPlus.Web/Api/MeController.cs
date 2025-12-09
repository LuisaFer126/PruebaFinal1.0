using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Domain.Repositories;

namespace TalentoPlus.Web.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class MeController : ControllerBase
{
    private readonly IEmployeeRepository _employeeRepo;

    public MeController(IEmployeeRepository employeeRepo)
        => _employeeRepo = employeeRepo;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var email = User.FindFirstValue(JwtRegisteredClaimNames.Email);
        var employee = await _employeeRepo.GetByEmailAsync(email!);
        if (employee == null) return NotFound();
        return Ok(new
        {
            employee.FullName,
            employee.Email,
            employee.Document,
            employee.Position,
            employee.Status
        });
    }
}