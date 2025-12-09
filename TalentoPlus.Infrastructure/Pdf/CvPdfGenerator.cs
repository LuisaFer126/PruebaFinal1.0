using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Infrastructure.Pdf;

public class CvPdfGenerator : ICvPdfGenerator
{
    public byte[] Generate(Employee e)
    {
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Header().Text($"Hoja de Vida - {e.FullName}")
                    .FontSize(20).Bold();

                page.Content().Column(col =>
                {
                    col.Item().Text($"Documento: {e.Document}");
                    col.Item().Text($"Email: {e.Email}");
                    col.Item().Text($"Teléfono: {e.Phone}");

                    col.Item().LineHorizontal(1);

                    col.Item().Text($"Cargo: {e.Position}");
                    col.Item().Text($"Salario: {e.Salary:C}");
                    col.Item().Text($"Fecha ingreso: {e.HireDate:d}");
                });
            });
        });

        return doc.GeneratePdf();
    }
}