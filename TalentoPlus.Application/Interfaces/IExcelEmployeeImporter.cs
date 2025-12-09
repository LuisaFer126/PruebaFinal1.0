namespace TalentoPlus.Application.Interfaces;

public interface IExcelEmployeeImporter
{
    Task<List<(string Document, string FullName, string Email, string DepartmentName)>> ParseAsync(Stream excelStream);
}