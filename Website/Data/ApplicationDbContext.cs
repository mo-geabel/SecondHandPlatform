using System;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Website.Models;

namespace Website.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductReport> ProductReports { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        public DbSet<Tag> Tags { get; set; }

        // Configure relationships
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // This is critical for Identity!

            // 1. Configure the SELLER relationship
            builder.Entity<Product>()
                .HasOne(p => p.User)                // A product has one Seller (User)
                .WithMany(u => u.Products)          // A User has many "Selling Products"
                .HasForeignKey(p => p.UserId)       // The foreign key is UserId
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a user if they have active products

            // 2. Configure the BUYER relationship
            builder.Entity<Product>()
                .HasOne(p => p.Buyer)               // A product might have one Buyer
                .WithMany()                         // A Buyer has many purchases
                .HasForeignKey(p => p.BuyerId)      // The foreign key is BuyerId
                .OnDelete(DeleteBehavior.Restrict); // Prevent cycles or accidental deletes

            // 3. Configure Many-to-Many: Product <-> Tag
            builder.Entity<Product>()
                .HasMany(p => p.Tags)
                .WithMany(t => t.Products)
                .UsingEntity(j => j.ToTable("ProductTags")); // Creates join table
        }
    }
}
