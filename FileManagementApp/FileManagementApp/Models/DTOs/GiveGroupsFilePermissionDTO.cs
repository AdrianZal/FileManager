using FileManagementApp.Util;

public class GiveGroupsFilePermissionDTO
{
    public Guid FileId { get; set; }
    public Guid UserId { get; set; }
    public List<Guid> GroupIds { get; set; } = new List<Guid>();
}

