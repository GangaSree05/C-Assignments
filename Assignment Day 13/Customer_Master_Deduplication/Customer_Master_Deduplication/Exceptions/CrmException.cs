namespace CustomerDeduplication.Exceptions;

public class CrmException : Exception
{
    public CrmException(string message)
        : base(message)
    {
    }

    public CrmException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
