using IdentityHub.Membership.Models;
using Microsoft.EntityFrameworkCore;

namespace IdentityHub.Membership.Contexts;

public partial class Context : DbContext
{
    public Context(DbContextOptions<Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Menu> Menu { get; set; }

    public virtual DbSet<MenuPermision> MenuPermision { get; set; }

    public virtual DbSet<Permision> Permision { get; set; }

    public virtual DbSet<Role> Role { get; set; }

    public virtual DbSet<RolePermision> RolePermision { get; set; }

    public virtual DbSet<User> User { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Menu>(entity =>
        {
            entity.Property(e => e.MenuId).ValueGeneratedNever();
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Url)
                .HasMaxLength(256)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MenuPermision>(entity =>
        {
            entity.HasKey(e => new { e.MenuId, e.PermisionCode });

            entity.HasOne(d => d.Menu).WithMany(p => p.MenuPermision)
                .HasForeignKey(d => d.MenuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MenuPermision_Menu");

            entity.HasOne(d => d.PermisionCodeNavigation).WithMany(p => p.MenuPermision)
                .HasForeignKey(d => d.PermisionCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MenuPermision_Permision");
        });

        modelBuilder.Entity<Permision>(entity =>
        {
            entity.HasKey(e => e.PermisionCode);

            entity.Property(e => e.PermisionCode).ValueGeneratedNever();
            entity.Property(e => e.Name)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.Property(e => e.RoleId).ValueGeneratedNever();
            entity.Property(e => e.Description)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RolePermision>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.MenuId, e.PermisionCode });

            entity.HasOne(d => d.Role).WithMany(p => p.RolePermision)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolePermision_Role");

            entity.HasOne(d => d.MenuPermision).WithMany(p => p.RolePermision)
                .HasForeignKey(d => new { d.MenuId, d.PermisionCode })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolePermision_MenuPermision");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.LastSession).HasColumnType("datetime");
            entity.Property(e => e.Password)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasMany(d => d.Role).WithMany(p => p.User)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserRole_Role"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserRole_User"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.IndexerProperty<Guid>("UserId");
                        j.IndexerProperty<Guid>("RoleId");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
