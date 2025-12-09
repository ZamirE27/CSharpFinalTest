namespace TalentoPlus.Domain.Exceptions;

public class FileImportException : DomainException
{
    public FileImportException(string message) : base(message)
    {
    }

    public FileImportException(string message, Exception innerException) : base(message, innerException)
    {
    }
}