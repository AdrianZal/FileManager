using FileManagementApp.Models;
using FileManagementApp.Util;
using Microsoft.EntityFrameworkCore;

namespace FileManagementApp.Services
{
    public class GroupsService(AppDbContext context) : IGroupsService
    {
        public async Task CreateGroupAsync(string name, Guid userId)
        {
            var userExists = await context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                throw new KeyNotFoundException("User not found.");
            }

            var group = new Group
            {
                Id = Guid.NewGuid(),
                Name = name,
                OwnerId = userId,
                CreatedAt = DateTimeOffset.UtcNow
            };
            context.Groups.Add(group);

            var groupMember = new GroupMember
            {
                GroupId = group.Id,
                UserId = userId,
                JoinedAt = DateTimeOffset.UtcNow,
                Role = (short)GruopPermissionRole.Owner
            };
            context.GroupMembers.Add(groupMember);

            await context.SaveChangesAsync();
        }

        public async Task<List<Group>> GetMyGroupsAsync(Guid userId)
        {
            var userExists = await context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                throw new KeyNotFoundException("User not found.");
            }

            var groups = await context.GroupMembers
                .Where(gm => gm.UserId == userId)
                .Select(gm => gm.Group)
                .ToListAsync();

            return groups; 
        }
    }
}