using System;
using System.Collections.Generic;

namespace FileManagementApp.Models;

public partial class FileHistory
{
    public Guid Id { get; set; }

    public Guid FileId { get; set; }

    public Guid UserId { get; set; }

    public short OperationType { get; set; }

    public DateTimeOffset OperationDate { get; set; }

    public string Details { get; set; } = null!;

    public virtual File File { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
