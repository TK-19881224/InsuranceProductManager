using Microsoft.EntityFrameworkCore;
using InsuranceProductManager.Models;

namespace InsuranceProductManager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<InsurancePolicy> InsurancePolicies { get; set; }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.CustomerId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<InsurancePolicy>(entity =>
            {
                entity.HasKey(e => e.PolicyId);
                entity.Property(e => e.PlanName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Premium).HasColumnType("decimal(18,2)");
                entity.Property(e => e.CoverageAmount).HasColumnType("decimal(18,2)");
            });
        }
    }
}