using Microsoft.EntityFrameworkCore;
using Siga.Modules.AccessControl.Domain.Entities;

namespace Siga.Modules.AccessControl.Infrastructure.Persistence;

public class AccessControlDbContext : DbContext
{
    public DbSet<User> Users { get; set; }

    public AccessControlDbContext(DbContextOptions<AccessControlDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("M_USUARIOS");

            entity.HasKey(e => e.Musuconst);

            entity.Property(e => e.Musuconst).HasColumnName("MUSUCONST").HasMaxLength(40);
            entity.Property(e => e.Musucodebar).HasColumnName("MUSUCODEBAR").HasMaxLength(6);
            entity.Property(e => e.Mgbcreauser).HasColumnName("MGBCREAUSER").HasMaxLength(30);
            entity.Property(e => e.Mgbcreadate).HasColumnName("MGBCREADATE");
            entity.Property(e => e.Mgbsysuser).HasColumnName("MGBSYSUSER").HasMaxLength(30);
            entity.Property(e => e.Mgbsysdate).HasColumnName("MGBSYSDATE");
            entity.Property(e => e.Musuestado).HasColumnName("MUSUESTADO").HasMaxLength(1);
            entity.Property(e => e.TokenRecovery).HasColumnName("TOKEN_RECOVERY").HasMaxLength(4000);
        });
    }
}
