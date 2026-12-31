namespace CustomerDeduplication.Exceptions;

public class DuplicateCustomerException : CrmException
{
    public DuplicateCustomerException(string message)
        : base(message)
    {
    }
}
