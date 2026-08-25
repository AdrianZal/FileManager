using FileManagementApp.Models;
using FileManagementApp.Util;

namespace FileManagementApp.Services
{
    public interface IFilesService
    {
        Task<List<Models.File>> GetMyFilesAsync(Guid userId);
        Task GiveUsersFilePermissionAsync(GiveUsersFilePermissionDTO request);
        Task GiveGroupsFileAccessAsync(GiveGroupsFilePermissionDTO request);
        Task UploadFileAsync(FileUploadDTO request);
        Task<(Stream FileStream, string MimeType, string FileName)> GetFileStreamAsync(Guid fileId, Guid userId);
        Task<List<Models.File>> GetGroupFilesAsync(Guid groupId, Guid userId);
    }
}
