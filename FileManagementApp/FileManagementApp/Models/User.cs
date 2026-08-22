using System;
using System.Collections.Generic;

namespace FileManagementApp.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string? LastName { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }

    public short Role { get; set; }

    public virtual ICollection<FileHistory> FileHistories { get; set; } = new List<FileHistory>();

    public virtual ICollection<FilePermission> FilePermissions { get; set; } = new List<FilePermission>();

    public virtual ICollection<File> Files { get; set; } = new List<File>();

    public virtual ICollection<GroupMember> GroupMembers { get; set; } = new List<GroupMember>();

    public virtual ICollection<Group> Groups { get; set; } = new List<Group>();
}
