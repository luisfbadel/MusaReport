using System.Net.Mail;

namespace MusaReport.Application.Common;

public static class EmailValidator
{
    public static bool IsValid(string email)
    {
        try
        {
            var addr = new MailAddress(email);
            return addr.Address.Equals(email, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}