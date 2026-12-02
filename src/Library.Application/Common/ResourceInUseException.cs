namespace Library.Application.Common;

public sealed class ResourceInUseException(string message, Exception innerException)
    : Exception(message, innerException)
{
}