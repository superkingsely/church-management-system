
using domain.src.Entities;
using Microsoft.AspNetCore.Identity;

namespace api.src.Auth.Password;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public PasswordVerificationResult VerifyPassword(
        User user,
        string hashedPassword,
        string providedPassword)
    {
        return _passwordHasher.VerifyHashedPassword(
            user,
            hashedPassword,
            providedPassword);
    }
}
