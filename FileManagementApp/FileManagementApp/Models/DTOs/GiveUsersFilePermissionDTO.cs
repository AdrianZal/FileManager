
using FileManagementApp.Util;

public class GiveUsersFilePermissionDTO
{
    public Guid FileId { get; set; }
    public Guid UserId { get; set; }
    public List<Guid> UserIds { get; set; } = new List<Guid>();
    public FilePermissionRole Role { get; set; }
}

