using Microsoft.AspNetCore.Http;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces.Services;

public interface IExcelImporterService
{
    Task<UploadFileRecord> ImportAsync(IFormFile file);
}