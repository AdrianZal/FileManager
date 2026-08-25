using FileManagementApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FileManagementApp.Services
{
    public class UsersService(AppDbContext context) : IUsersService
    {
        public async Task<Guid?> GetUserIdByEmailAsync(string email, Guid excludeUserId)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var normalizedEmail = email.Trim().ToLowerInvariant();

            var user = await context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail && u.Id != excludeUserId);

            return user?.Id;
        }
    }
}
