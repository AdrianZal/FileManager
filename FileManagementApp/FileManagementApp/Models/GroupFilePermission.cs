using System;
using System.Collections.Generic;

namespace FileManagementApp.Models;

public partial class GroupFilePermission
{
    public Guid GroupId { get; set; }

    public Guid FileId { get; set; }

    public short AccessLevel { get; set; }

    public DateTimeOffset GrantedAt { get; set; }

    public virtual File File { get; set; } = null!;

    public virtual Group Group { get; set; } = null!;
}
