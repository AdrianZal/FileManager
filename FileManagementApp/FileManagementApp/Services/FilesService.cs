using System;
using Azure.Core;
using FileManagementApp.Models;
using FileManagementApp.Util;
using Microsoft.EntityFrameworkCore;

namespace FileManagementApp.Services
{
    public class FilesService(AppDbContext context) : IFilesService
    {
        public async Task<List<Models.File>> GetMyFilesAsync(Guid userId)
        {
            var userExists = await context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                throw new KeyNotFoundException("User not found.");
            }

            var files = await context.FilePermissions
                .Where(fp => fp.UserId == userId)
                .Select(fp => fp.File)
                .ToListAsync();

            return files;
        }

        public async Task GiveUsersFilePermissionAsync(GiveUsersFilePermissionDTO request)
        {
            var userExists = await context.Users.AnyAsync(u => u.Id == request.UserId);
            if (!userExists)
            {
                throw new KeyNotFoundException("User not found.");
            }

            var fileExists = await context.Files.AnyAsync(f => f.Id == request.FileId);
            if (!fileExists)
            {
                throw new KeyNotFoundException("File not found.");
            }

            var filePermission = await context.FilePermissions.FirstOrDefaultAsync(
                fp => fp.FileId == request.FileId 
                && fp.UserId == request.UserId 
                && (fp.AccessLevel == (short)FilePermissionRole.Owner || fp.AccessLevel == (short)FilePermissionRole.Admin)
            );
            if (filePermission == null)
            {
                throw new UnauthorizedAccessException("You do not have permission to give access to this file.");
            }

            foreach (var userId in request.UserIds)
            {
                var userPermission = await context.FilePermissions.FirstOrDefaultAsync(
                    fp => fp.FileId == request.FileId && fp.UserId == userId
                );
                if (userPermission != null)
                {
                    userPermission.AccessLevel = (short)request.Role;
                    userPermission.GrantedAt = DateTimeOffset.UtcNow;
                    context.FilePermissions.Update(userPermission);
                }
                else
                {
                    var newPermission = new FilePermission
                    {
                        FileId = request.FileId,
                        UserId = userId,
                        AccessLevel = (short)request.Role,
                        GrantedAt = DateTimeOffset.UtcNow
                    };
                    await context.FilePermissions.AddAsync(newPermission);
                }
            }
            await context.SaveChangesAsync();

            await LogDB(request.UserId, request.FileId, OperationType.PermissionChange, $"User '{request.UserId}' granted access to file '{request.FileId}' for users: {string.Join(", ", request.UserIds)}.");
        }

        public async Task GiveGroupsFileAccessAsync(GiveGroupsFilePermissionDTO request)
        {
            var userExists = await context.Users.AnyAsync(u => u.Id == request.UserId);
            if (!userExists)
            {
                throw new KeyNotFoundException("User not found.");
            }

            var fileExists = await context.Files.AnyAsync(f => f.Id == request.FileId);
            if (!fileExists)
            {
                throw new KeyNotFoundException("File not found.");
            }

            var filePermission = await context.FilePermissions.FirstOrDefaultAsync(
                fp => fp.FileId == request.FileId 
                && fp.UserId == request.UserId 
                && (fp.AccessLevel == (short)FilePermissionRole.Owner || fp.AccessLevel == (short)FilePermissionRole.Admin)
            );

            if (filePermission == null)
            {
                throw new UnauthorizedAccessException("You do not have permission to give access to this file.");
            }

            foreach (var groupId in request.GroupIds)
            {
                var groupPermission = await context.GroupFilePermissions.FirstOrDefaultAsync(
                    fp => fp.FileId == request.FileId && fp.GroupId == groupId
                );
                if (groupPermission != null)
                {
                    groupPermission.AccessLevel = (short)FilePermissionRole.User;
                    groupPermission.GrantedAt = DateTimeOffset.UtcNow;
                    context.GroupFilePermissions.Update(groupPermission);
                }
                else
                {
                    var newPermission = new GroupFilePermission
                    {
                        FileId = request.FileId,
                        GroupId = groupId,
                        AccessLevel = (short)FilePermissionRole.User,
                        GrantedAt = DateTimeOffset.UtcNow
                    };
                    await context.GroupFilePermissions.AddAsync(newPermission);
                }
            }
            await context.SaveChangesAsync();

            await LogDB(request.UserId, request.FileId, OperationType.PermissionChange, $"User '{request.UserId}' granted access to file '{request.FileId}' for groups: {string.Join(", ", request.GroupIds)}.");
        }

        public async Task UploadFileAsync(FileUploadDTO request)
        {
            var userExists = await context.Users.AnyAsync(u => u.Id == request.OwnerId);
            if (!userExists)
            {
                throw new KeyNotFoundException("User not found.");
            }

            var file = new Models.File
            {
                Id = request.FileId,
                OwnerId = request.OwnerId,
                Name = request.FileName,
                StoragePath = request.StoragePath,
                MimeType = request.MimeType,
                SizeBytes = request.SizeBytes,
                ChecksumSha256 = request.ChecksumSha256,
                Visibility = request.Visibility,
                UploadedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            await context.Files.AddAsync(file);

            var ownerPermission = new FilePermission
            {
                FileId = request.FileId,
                UserId = request.OwnerId,
                AccessLevel = (short)FilePermissionRole.Owner,
                GrantedAt = DateTimeOffset.UtcNow
            };

            await context.FilePermissions.AddAsync(ownerPermission);
            await context.SaveChangesAsync();

            await LogDB(request.OwnerId, request.FileId, OperationType.Upload, $"File '{request.FileName}' uploaded by '{request.OwnerId}'.");
        }

        public async Task<(Stream FileStream, string MimeType, string FileName)> GetFileStreamAsync(Guid fileId, Guid userId)
        {
            var hasUserAccess = await context.FilePermissions
                .AnyAsync(fp => fp.FileId == fileId && fp.UserId == userId);

            var hasGroupAccess = await context.GroupFilePermissions
                .Where(gfp => gfp.FileId == fileId)
                .Join(context.GroupMembers,
                      gfp => gfp.GroupId,
                      gm => gm.GroupId,
                      (gfp, gm) => gm.UserId)
                .AnyAsync(memberUserId => memberUserId == userId);

            if (!hasUserAccess && !hasGroupAccess)
            {
                throw new UnauthorizedAccessException("You do not have permission to access this file.");
            }

            var file = await context.Files.FindAsync(fileId);
            if (file == null)
            {
                throw new KeyNotFoundException("File not found.");
            }

            if (string.IsNullOrEmpty(file.StoragePath) || !System.IO.File.Exists(file.StoragePath))
            {
                throw new FileNotFoundException("Physical file not found on the server.");
            }

            var stream = new FileStream(file.StoragePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var mimeType = !string.IsNullOrEmpty(file.MimeType) ? file.MimeType : "application/octet-stream";

            await LogDB(userId, fileId, OperationType.Download, $"File '{file.Name}' downloaded by '{userId}'.");

            return (stream, mimeType, file.Name);
        }

        public async Task<List<Models.File>> GetGroupFilesAsync(Guid groupId, Guid userId)
        {
            var isMember = await context.GroupMembers
                .AnyAsync(gm => gm.GroupId == groupId && gm.UserId == userId);

            if (!isMember)
            {
                throw new UnauthorizedAccessException("You are not a member of this group.");
            }

            var files = await context.GroupFilePermissions
                .Where(gfp => gfp.GroupId == groupId)
                .Select(gfp => gfp.File)
                .ToListAsync();

            return files;
        }

        private async Task LogDB(Guid userId, Guid fileId, OperationType type,string details)
        {
            try
            {
                FileHistory log = new FileHistory
                {
                    Id = Guid.CreateVersion7(),
                    UserId = userId,
                    FileId = fileId,
                    OperationType = (short)type,
                    Details = details,
                    OperationDate = DateTimeOffset.UtcNow
                };
                await context.FileHistories.AddAsync(log);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to log operation: {ex.Message}");
            }
        }
    }
}
