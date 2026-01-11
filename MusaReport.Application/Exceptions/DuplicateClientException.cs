namespace MusaReport.Application.Exceptions;

public sealed class DuplicateClientException : Exception
{
    public DuplicateClientException(string message) : base(message) { }
}