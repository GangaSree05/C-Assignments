namespace CustomerDeduplication.Extensions;

public static class CustomerExtensions
{
    public static string NormalizeEmail(this string email)
    {
        ArgumentNullException.ThrowIfNull(email);

        return email.Trim().ToLowerInvariant();
    }

    public static string MaskPhone(this string phone)
    {
        ArgumentNullException.ThrowIfNull(phone);

        if (phone.Length <= 4)
            return "****";

        return new string('*', phone.Length - 4)
               + phone[^4..];
    }
}
