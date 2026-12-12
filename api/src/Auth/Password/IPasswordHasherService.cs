
using domain.src.Entities;
using Microsoft.AspNetCore.Identity;

namespace api.src.Auth.Password;

public interface IPasswordHasherService
{
    string HashPassword(User user, string password);

    PasswordVerificationResult VerifyPassword(
        User user,
        string hashedPassword,
        string providedPassword);
}
