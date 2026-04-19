namespace IdentityService.Data.Entities;

public class Employer
{
    public int EmployerId { get; set; }
    public int UserId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
}
