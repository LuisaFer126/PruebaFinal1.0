using OfficeOpenXml;
using TalentoPlus.Application.Interfaces;

namespace TalentoPlus.Infrastructure.Excel;

public class ExcelEmployeeImporter : IExcelEmployeeImporter
{
    public Task<List<(string Document, string FullName, string Email, string DepartmentName)>> ParseAsync(Stream excelStream)
    {
        var result = new List<(string, string, string, string)>();

        using var package = new ExcelPackage(excelStream);

        if (package.Workbook.Worksheets.Count == 0)
            return Task.FromResult(result);

        var ws = package.Workbook.Worksheets[0];

        var row = 2; // suponiendo encabezados en fila 1
        while (true)
        {
            var doc = ws.Cells[row, 1].Text;
            if (string.IsNullOrWhiteSpace(doc))
                break;

            var fullName = ws.Cells[row, 2].Text;
            var email = ws.Cells[row, 3].Text;
            var dept = ws.Cells[row, 4].Text;

            if (string.IsNullOrWhiteSpace(dept))
                dept = "General";

            result.Add((doc, fullName, email, dept));
            row++;
        }

        return Task.FromResult(result);
    }
}