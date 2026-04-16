using System.Text.RegularExpressions;
using Ballastlane.Application.DTOs.Users;

namespace Ballastlane.Application.Validators;

public partial class UserValidator
{
    private const int MinPasswordLength = 8;

    public ValidationResult ValidateRegistration(CreateUserRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Email))
            errors.Add("Email is required.");
        else if (!EmailRegex().IsMatch(request.Email))
            errors.Add("Invalid email format.");

        if (string.IsNullOrWhiteSpace(request.FullName))
            errors.Add("Full name is required.");

        ValidatePassword(request.Password, errors);

        return new ValidationResult(errors);
    }

    public ValidationResult ValidateLogin(LoginRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Email))
            errors.Add("Email is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            errors.Add("Password is required.");

        return new ValidationResult(errors);
    }

    private static void ValidatePassword(string password, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            errors.Add("Password is required.");
            return;
        }

        if (password.Length < MinPasswordLength)
            errors.Add($"Password must be at least {MinPasswordLength} characters.");

        if (!password.Any(char.IsUpper))
            errors.Add("Password must contain at least one uppercase letter.");

        if (!password.Any(char.IsDigit))
            errors.Add("Password must contain at least one digit.");

        if (!password.Any(c => !char.IsLetterOrDigit(c)))
            errors.Add("Password must contain at least one special character.");
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
