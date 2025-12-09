using TalentoPlus.Domain.Enums;

namespace TalentoPlus.Domain.Entities;

public class UploadFileRecord
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public FileImportStatus Status { get; set; } = FileImportStatus.Pending;

    public int TotalRows { get; set; } = 0;
    public int ProcessedRows { get; set; } = 0;
    public int CreatedCount { get; set; } = 0;
    public int UpdatedCount { get; set; } = 0;
    public string? ErrorMessage { get; set; } = null;
}