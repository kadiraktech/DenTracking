namespace DenTracking.Business.Validators;

public static class PasswordPolicyValidator
{
    public static bool IsValid(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
        {
            return false;
        }

        var hasUpper = password.Any(char.IsUpper);
        var hasLower = password.Any(char.IsLower);
        var hasDigit = password.Any(char.IsDigit);
        return hasUpper && hasLower && hasDigit;
    }

    public static string RequirementMessage => "Sifre en az 8 karakter, en az bir buyuk harf, bir kucuk harf ve bir rakam icermelidir.";
}

