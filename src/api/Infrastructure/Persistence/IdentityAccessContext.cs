

using Microsoft.EntityFrameworkCore;

public class IdentityAccessContext : DbContext
{

    public DbSet<UserEntity> Users { get; set; }

    public IdentityAccessContext(DbContextOptions<IdentityAccessContext> options) : base(options) { }
}