using System.ComponentModel.DataAnnotations;

public class GroupCreationDTO
{
    [Required(ErrorMessage = "Group name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Group name must contain 3-100 characters.")]
    public string Name { get; set; } = string.Empty;
}