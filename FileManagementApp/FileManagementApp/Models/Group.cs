using System;
using System.Collections.Generic;

namespace FileManagementApp.Models;

public partial class Group
{
    public Guid Id { get; set; }

    public Guid OwnerId { get; set; }

    public string Name { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }

    public virtual ICollection<GroupFilePermission> GroupFilePermissions { get; set; } = new List<GroupFilePermission>();

    public virtual ICollection<GroupMember> GroupMembers { get; set; } = new List<GroupMember>();

    public virtual User Owner { get; set; } = null!;
}
