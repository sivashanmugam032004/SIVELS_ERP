using ERP.API.Models;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Models;
using System.Reflection.Emit;

namespace SIVELS_ERP.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<CustomerMaster> CustomerMasters { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .ToTable("USERS")
                .HasIndex(u => u.MobileNumber)
                .IsUnique();

            modelBuilder.Entity<CustomerMaster>()
                .ToTable("CUSTOMERMASTER")
                .HasOne(c => c.User)
                .WithOne(u => u.CustomerMaster)
                .HasForeignKey<CustomerMaster>(c => c.UserId);

            // RBAC tables - composite keys since they don't have a single Id column
            modelBuilder.Entity<RolePermission>()
                .ToTable("RolePermissions")
                .HasKey(rp => new { rp.PermissionId, rp.RoleId });

            modelBuilder.Entity<UserRole>()
                .ToTable("UserRoles")
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<Permission>()
                .ToTable("Permissions");

            modelBuilder.Entity<Role>()
                .ToTable("Roles");
        }
    }
}