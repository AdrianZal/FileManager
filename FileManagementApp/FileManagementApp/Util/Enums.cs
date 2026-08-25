namespace FileManagementApp.Util;

public enum FilePermissionRole : short
{
    Owner = short.MaxValue,
    Admin = short.MaxValue - 1,
    User = 0
}
public enum GruopPermissionRole : short
{
    Owner = short.MaxValue,
    Admin = short.MaxValue - 1,
}
public enum UserRole : short
{
    Admin = short.MaxValue,
    User = 0
}

public enum OperationType : short
{
    Upload = 0,
    Download = 1,
    Delete = 2,
    PermissionChange = 3,
}

public enum FileVisibility : short
{
    OwnerOnly = 0,
}





