using SubscriberManagementSystem.Data.SeedHeper;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SubscriberManagementSystem.Data.Models;
using System.Net.Mail;
using System.Security.Principal;

namespace SubscriberManagementSystem.Data.DbContext
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { 
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            //SeedHelper.Seed(builder);

            base.OnModelCreating(builder);
            //builder.Entity<UserType>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Page>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Beneficiary>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<BeneficiaryInformation>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Children>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Beneficiary>().HasQueryFilter(x => !x.IsDeleted);
            //builder.Entity<Service>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Wives>().HasQueryFilter(x => !x.IsDeleted);

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Constant> Constants { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Page> Pages { get; set; }
        public DbSet<PageCategory> PageCategories { get; set; }
        public DbSet<Beneficiary> Beneficiaries { get; set; }
        public DbSet<BeneficiaryInformation> BeneficiaryInformations { get; set; }
       

    }
    
}
