namespace BuildingBlocks.Exceptions;

public class InternalServerException(string message, string? details = null) : Exception(message)
{
    public string? Details { get; } = details;
}
