using System.ComponentModel.DataAnnotations;

namespace IdentityService.Data.Entities;

public class PreApprovedStudent
{
    [Key]
    public int PreApprovedId { get; set; }
    public string StudentEmail { get; set; } = string.Empty;
    public bool IsRegistered { get; set; }
}
