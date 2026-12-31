namespace CustomerDeduplication.Exceptions;

public class InvalidCustomerException : CrmException
{
    public InvalidCustomerException(string message)
        : base(message)
    {
    }

    public InvalidCustomerException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}
