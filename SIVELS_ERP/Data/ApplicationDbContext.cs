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
        }
    }
}