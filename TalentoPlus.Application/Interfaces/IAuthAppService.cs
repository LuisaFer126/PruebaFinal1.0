using TalentoPlus.Application.DTOs;

namespace TalentoPlus.Application.Interfaces;

public interface IAuthAppService
{
    Task RegisterEmployeeAsync(RegisterEmployeeRequest request);
    Task<string> LoginAsync(string email, string password);
}