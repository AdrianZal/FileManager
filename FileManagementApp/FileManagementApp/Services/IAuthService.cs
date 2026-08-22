using FileManagementApp.Models;

namespace FileManagementApp.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterRequestDTO request);
        Task<User?> AuthenticateAsync(LoginRequestDTO request);
    }
}
