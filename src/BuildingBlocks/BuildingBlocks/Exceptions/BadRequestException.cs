namespace BuildingBlocks.Exceptions;

public class BadRequestException(string message, string? details = null) : Exception(message)
{
    public string? Details { get; } = details;
}
