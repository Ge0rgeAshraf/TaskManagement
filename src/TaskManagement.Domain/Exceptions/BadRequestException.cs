namespace TaskManagement.Domain.Exceptions;

/// <summary>
/// Exception thrown when a bad request is detected at the domain level.
/// </summary>
public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message) { }
}
