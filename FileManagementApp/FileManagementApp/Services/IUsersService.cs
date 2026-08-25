namespace FileManagementApp.Services
{
    public interface IUsersService
    {
        Task<Guid?> GetUserIdByEmailAsync(string email, Guid excludeUserId);
    }
}
