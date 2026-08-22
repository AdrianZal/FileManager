using System;
using System.Collections.Generic;

namespace FileManagementApp.Models;

public partial class File
{
    public Guid Id { get; set; }

    public Guid OwnerId { get; set; }

    public string Name { get; set; } = null!;

    public string StoragePath { get; set; } = null!;

    public string MimeType { get; set; } = null!;

    public long SizeBytes { get; set; }

    public string ChecksumSha256 { get; set; } = null!;

    public short Visibility { get; set; }

    public DateTimeOffset UploadedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public virtual ICollection<FileHistory> FileHistories { get; set; } = new List<FileHistory>();

    public virtual ICollection<FilePermission> FilePermissions { get; set; } = new List<FilePermission>();

    public virtual ICollection<GroupFilePermission> GroupFilePermissions { get; set; } = new List<GroupFilePermission>();

    public virtual User Owner { get; set; } = null!;
}
