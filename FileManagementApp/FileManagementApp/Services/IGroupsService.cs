using FileManagementApp.Models;

namespace FileManagementApp.Services
{
    public interface IGroupsService
    {
        Task CreateGroupAsync(string name, Guid userId);
        Task<List<Group>> GetMyGroupsAsync(Guid userId);
    }
}