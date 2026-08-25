using System.Numerics;
using FileManagementApp.Models;
using FileManagementApp.Util;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FileManagementApp.Services
{
    public class AuthService(AppDbContext context, IPasswordHasher<User> passwordHasher) : IAuthService
    {
        public async Task<User?> AuthenticateAsync(LoginRequestDTO request)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null)
            {
                return null;
            }

            var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return user;
        }

        public async Task RegisterAsync(RegisterRequestDTO request)
        {
            if (await context.Users.AnyAsync(p => p.Email.ToLower() == request.Email.ToLower()))
            {
                throw new InvalidOperationException("Email already in use.");
            }

            var user = new User
            {
                Id = Guid.CreateVersion7(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                CreatedAt = DateTimeOffset.UtcNow,
                Role = (short)UserRole.User
            };
            user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

            context.Users.Add(user);
            await context.SaveChangesAsync();
        }
    }
}
