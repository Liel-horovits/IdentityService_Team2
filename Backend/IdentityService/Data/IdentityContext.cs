using IdentityService.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Data;

public class IdentityContext : DbContext
{
    public IdentityContext(DbContextOptions<IdentityContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<PreApprovedStudent> PreApprovedStudents => Set<PreApprovedStudent>();
    public DbSet<Employer> Employers => Set<Employer>();
    public DbSet<Admin> Admins => Set<Admin>();
}
