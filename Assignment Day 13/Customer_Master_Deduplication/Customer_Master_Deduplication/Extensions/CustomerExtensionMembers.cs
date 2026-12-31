using CustomerDeduplication.Models;

namespace CustomerDeduplication.Extensions;

public static class CustomerExtensionMembers
{
    extension(Customer customer)
    {
        public string NormalizedEmail =>
            customer.Email.Trim().ToLowerInvariant();

        public string MaskedPhone =>
            customer.Phone.Length <= 4
                ? "****"
                : new string('*', customer.Phone.Length - 4)
                  + customer.Phone[^4..];
    }
}
