using ERP.API.Models;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Models;
using SIVELS_ERP.Models.Agent;
using SIVELS_ERP.Models.Masters;
using SIVELS_ERP.Models.RM;
using SivelsERP.Models.Masters;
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
        public DbSet<GenderMaster> GenderMasters { get; set; }
        public DbSet<MaritalStatusMaster> MaritalStatusMasters { get; set; }
        public DbSet<BankMaster> BankMasters { get; set; }
        public DbSet<BankBranch> BankBranches { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<EmploymentTypeMaster> EmploymentTypes { get; set; }
        public DbSet<InterestTypeMaster> InterestTypeMasters { get; set; }
        public DbSet<TitleMaster> TitleMasters { get; set; }
        public DbSet<RelationshipMaster> RelationshipMasters { get; set; }  
        public DbSet<SourcingChannelMaster> SourcingChannelMasters { get; set; }
        public DbSet<DocumentTypeMaster> DocumentTypeMasters { get; set; }
        public DbSet<StatusRoleMaster> StatusRoleMasters { get; set; }
        public DbSet<StatusMaster> StatusMasters { get; set; }
        public DbSet<LoanTypeMaster> LoanTypeMasters { get; set; }
        public DbSet<LoanProductMaster> LoanProductMasters { get; set; }
        public DbSet<LoanPurposeMaster> LoanPurposeMasters { get; set; }
        public DbSet<LoanTransactionTypeMaster> LoanTransactionTypeMasters { get; set; }
        public DbSet<CountryMaster> CountryMasters { get; set; }
        public DbSet<DistrictMaster> DistrictMasters { get; set; }
        public DbSet<AgentMaster> AgentMasters { get; set; }
        public DbSet<AgentAddCustomer> AgentAddCustomers { get; set; }
        public DbSet<EmploymentTypeDocumentMapping> EmploymentTypeDocumentMappings { get; set; }
        public DbSet<AgentCustomerDocument> AgentCustomerDocuments { get; set; }
        public DbSet<ApplicationProductDetails> ApplicationProductDetails { get; set; }
        public DbSet<VerificationMaster> VerificationMasters { get; set; }
        public DbSet<ApplicationKYCDocuments> ApplicationKYCDocuments { get; set; }
        public DbSet<ReligionMaster> ReligionMasters { get; set; }
        public DbSet<CasteMaster> CasteMasters { get; set; }
        public DbSet<ApplicationPersonalInformation> ApplicationPersonalInformations { get; set; }
        public DbSet<LoanProductVariationMaster> LoanProductVariationMasters { get; set; }
        public DbSet<RMMaster> RMMasters { get; set; }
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

            modelBuilder.Entity<GenderMaster>()
                  .ToTable("GENDERMASTER");

            modelBuilder.Entity<MaritalStatusMaster>()
                  .ToTable("MARITALSTATUSMASTER");
            modelBuilder.Entity<BankMaster>()
                   .ToTable("BANKMASTER")
                   .HasIndex(bankMaster => bankMaster.BankCode)
                   .IsUnique();

            modelBuilder.Entity<BankBranch>()
               .ToTable("BANKBRANCHMASTER")
               .HasIndex(b => new { b.BankId, b.BranchCode })
               .IsUnique();

            modelBuilder.Entity<State>()
              .ToTable("STATEMASTER")
              .HasIndex(s => s.StateCode)
              .IsUnique();

            modelBuilder.Entity<City>()
             .ToTable("CITYMASTER")
             .HasIndex(c => c.CityCode)
             .IsUnique();

            modelBuilder.Entity<EmploymentTypeMaster>()
              .ToTable("EMPLOYMENTTYPEMASTER")
              .HasIndex(e => e.EmploymentCode)
              .IsUnique();

            modelBuilder.Entity<InterestTypeMaster>()
                .ToTable("InterestTypeMaster");

           
            modelBuilder.Entity<TitleMaster>()
                .ToTable("TitleMaster");

         
            modelBuilder.Entity<RelationshipMaster>()
                .ToTable("RelationshipMaster")
                .HasIndex(r => r.RelationshipCode)
                .IsUnique();

          
            modelBuilder.Entity<SourcingChannelMaster>()
                .ToTable("SourcingChannelMaster")
                .HasIndex(s => s.SourcingChannelCode)
                .IsUnique();

            
            modelBuilder.Entity<DocumentTypeMaster>()
                .ToTable("DocumentTypeMaster")
                .HasIndex(d => d.DocumentTypeCode)
                .IsUnique();

            modelBuilder.Entity<StatusRoleMaster>()
               .ToTable("StatusRoleMaster")
               .HasIndex(sr => sr.RoleCode)
               .IsUnique();

            modelBuilder.Entity<StatusMaster>()
                .ToTable("StatusMaster")
                .HasIndex(s => s.StatusCode)
                .IsUnique();

            modelBuilder.Entity<LoanTypeMaster>()
              .ToTable("LoanTypeMaster")
              .HasIndex(l => l.TypeCode)
              .IsUnique();

            modelBuilder.Entity<LoanProductMaster>()
               .ToTable("LoanProductMaster")
               .HasIndex(p => p.ProductCode)
               .IsUnique();

            modelBuilder.Entity<LoanProductMaster>()
                .HasOne(p => p.LoanType)
                .WithMany()
                .HasForeignKey(p => p.LoanTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            
            modelBuilder.Entity<LoanPurposeMaster>()
                .ToTable("LoanPurposeMaster")
                .HasIndex(l => l.PurposeCode)
                .IsUnique();

            modelBuilder.Entity<LoanPurposeMaster>()
                .HasOne(l => l.LoanProduct)
                .WithMany()
                .HasForeignKey(l => l.LoanProductId)
                .OnDelete(DeleteBehavior.Restrict);

            
            modelBuilder.Entity<LoanTransactionTypeMaster>()
                .ToTable("LoanTransactionTypeMaster")
                .HasIndex(t => t.TransactionTypeCode)
                .IsUnique();

            modelBuilder.Entity<CountryMaster>()
                .ToTable("CountryMaster")
                .HasIndex(c => c.CountryCode)
                .IsUnique();

            modelBuilder.Entity<DistrictMaster>()
              .ToTable("DistrictMaster")
              .HasIndex(d => new { d.StateId, d.DistrictCode })
              .IsUnique();

            modelBuilder.Entity<AgentMaster>()
              .ToTable("AgentMaster")
              .HasIndex(a => a.AgentCode)
              .IsUnique();

            modelBuilder.Entity<AgentAddCustomer>()
               .ToTable("AgentAddCustomer");

            modelBuilder.Entity<EmploymentTypeDocumentMapping>()
              .ToTable("EmploymentTypeDocumentMapping")
              .HasIndex(m => new { m.EmploymentTypeId, m.DocumentTypeId })
              .IsUnique();

            modelBuilder.Entity<AgentCustomerDocument>()
              .ToTable("AgentCustomerDocument");

            modelBuilder.Entity<ApplicationProductDetails>()
              .ToTable("ApplicationProductDetails");

            modelBuilder.Entity<VerificationMaster>()
             .ToTable("VerificationMaster")
             .HasIndex(v => v.VerificationCode)
             .IsUnique();

            modelBuilder.Entity<ApplicationKYCDocuments>()
             .ToTable("ApplicationKYCDocuments");

            modelBuilder.Entity<ReligionMaster>()
              .ToTable("RELIGIONMASTER")
              .HasIndex(r => r.ReligionCode)
              .IsUnique();

            modelBuilder.Entity<ReligionMaster>()
                .HasIndex(r => r.ReligionName)
                .IsUnique();

            modelBuilder.Entity<CasteMaster>()
                .ToTable("CASTEMASTER")
                .HasIndex(c => c.CasteCode)
                .IsUnique();

            modelBuilder.Entity<CasteMaster>()
                .HasIndex(c => new { c.ReligionId, c.CasteName })
                .IsUnique();

            modelBuilder.Entity<CasteMaster>()
                .HasOne(c => c.Religion)
                .WithMany()
                .HasForeignKey(c => c.ReligionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationPersonalInformation>()
                .ToTable("ApplicationPersonalInformation");

            modelBuilder.Entity<LoanProductVariationMaster>()
               .ToTable("LoanProductVariationMaster")
               .HasIndex(v => new { v.LoanProductId, v.VariationCode })
              .IsUnique();

            modelBuilder.Entity<RMMaster>()
              .ToTable("RMMaster")
              .HasIndex(r => r.RMCode)
              .IsUnique();
        }
    }
}