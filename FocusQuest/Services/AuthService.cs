using System.Text.RegularExpressions;
using FocusQuest.Exceptions;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace FocusQuest.Services;

/// <summary>
/// Handles secure user registration and login using salted PBKDF2 password hashing,
/// unique email checks (BR-01), strong password enforcement, and 15-minute lockout
/// after 5 consecutive failed logins (BR-02).
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IAdminRepository _adminRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    private static readonly Regex EmailPattern =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public AuthService(
        IUserRepository userRepository,
        IAdminRepository adminRepository,
        IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _adminRepository = adminRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<User> RegisterAsync(string name, string email, string password, string role = "Student")
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2)
            throw new ValidationException("Full name must be at least 2 characters long.", nameof(name));

        if (string.IsNullOrWhiteSpace(email) || !EmailPattern.IsMatch(email.Trim()))
            throw new ValidationException("Please enter a valid email address.", nameof(email));

        ValidatePasswordStrength(password);

        var normalizedEmail = email.Trim().ToLowerInvariant();
        if (await _userRepository.EmailExistsAsync(normalizedEmail))
            throw new RuleViolationException(
                "This email address is already registered.",
                "EMAIL_ALREADY_EXISTS");

        var requestedRole = string.IsNullOrWhiteSpace(role) ? "Student" : role.Trim();
        User newUser;

        if (string.Equals(requestedRole, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            if (await HasAnyAdminAsync())
                throw new RuleViolationException(
                    "Admin accounts can only be assigned by an existing Administrator.",
                    "ADMIN_SELF_REGISTER_FORBIDDEN");

            newUser = new Admin();
        }
        else if (string.Equals(requestedRole, "Mentor", StringComparison.OrdinalIgnoreCase))
        {
            newUser = new Mentor();
        }
        else
        {
            newUser = new Student();
        }

        newUser.Name = name.Trim();
        newUser.Email = normalizedEmail;
        newUser.CreatedAtUtc = DateTime.UtcNow;
        newUser.PasswordHash = _passwordHasher.HashPassword(newUser, password);

        await _userRepository.AddAsync(newUser);
        await _userRepository.SaveChangesAsync();

        return newUser;
    }

    public async Task<User> LoginAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new ValidationException("Email and password are required.");

        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail);

        if (user is null)
            throw new ValidationException("Invalid email or password.");

        if (!user.IsActive)
            throw new RuleViolationException(
                "This account has been deactivated by an administrator.",
                "ACCOUNT_INACTIVE");

        var utcNow = DateTime.UtcNow;
        if (user.IsLockedOut(utcNow))
        {
            var minutesRemaining = Math.Max(1, (int)Math.Ceiling((user.LockoutEndUtc!.Value - utcNow).TotalMinutes));
            throw new RuleViolationException(
                $"Account is temporarily locked due to multiple failed login attempts. Try again in {minutesRemaining} minute(s).",
                "ACCOUNT_LOCKED");
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (verification == PasswordVerificationResult.Failed)
        {
            var rules = await _adminRepository.GetRuleConfigAsync();
            user.RecordFailedLogin(utcNow, rules.MaxFailedLoginAttempts, rules.LockoutMinutes);
            await _userRepository.SaveChangesAsync();

            if (user.IsLockedOut(utcNow))
            {
                throw new RuleViolationException(
                    $"Account locked for {rules.LockoutMinutes} minutes after {rules.MaxFailedLoginAttempts} consecutive failed login attempts.",
                    "ACCOUNT_LOCKED");
            }

            throw new ValidationException("Invalid email or password.");
        }

        user.ResetFailedLogins();
        await _userRepository.SaveChangesAsync();
        return user;
    }

    public async Task<bool> HasAnyAdminAsync()
    {
        var users = await _userRepository.GetAllUsersAsync();
        return users.Any(u => u is Admin);
    }

    private static void ValidatePasswordStrength(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            throw new ValidationException(
                "Password is too weak. It must be at least 8 characters and include an uppercase letter, a lowercase letter, and a number.",
                nameof(password));

        var hasUpper = password.Any(char.IsUpper);
        var hasLower = password.Any(char.IsLower);
        var hasDigit = password.Any(char.IsDigit);

        if (!hasUpper || !hasLower || !hasDigit)
            throw new ValidationException(
                "Password is too weak. It must include at least one uppercase letter, one lowercase letter, and one digit.",
                nameof(password));
    }
}
