namespace IdentityService.Data.Entities;

public class Admin
{
    public int AdminId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
}
