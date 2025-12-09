using QuestPDF.Fluent;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces.Services;

namespace TalentoPlus.Infrastructure.Services;

public class PdfGeneratorService : IPdfGeneratorService
{
    public async Task<byte[]> GenerateEmployeeCvAsync(Employee employee)
    {
        var doc = QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(QuestPDF.Helpers.PageSizes.A4);
                page.Margin(20);
                page.Content()
                    .Column(col =>
                    {
                        col.Item().Text($"Hoja de Vida: {employee.FirstName} {employee.LastName}");
                        col.Item().Text($"Documento: {employee.DocumentNumber}");
                        col.Item().Text($"Email: {employee.Email}");
                        col.Item().Text($"Cargo: {employee.Position}");
                        col.Item().Text($"Departamento: {employee.Department?.Name}");
                        col.Item().Text($"Perfil: {employee.ProfessionalProfile}");
                    });
            });
        });

        return doc.GeneratePdf();
    }
}