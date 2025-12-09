namespace TalentoPlus.Application.Interfaces;

public interface IUserAccountService
{
    Task CreateEmployeeUserAsync(string email, string password);
    Task<string> GenerateJwtTokenAsync(string email);
}