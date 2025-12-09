using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces.Services;

public interface IPdfGeneratorService
{
    Task<byte[]> GenerateEmployeeCvAsync(Employee employee);
}