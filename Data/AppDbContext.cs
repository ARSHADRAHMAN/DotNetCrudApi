using Microsoft.EntityFrameworkCore;
using DotNetCrudApi.Models;
using System;

namespace DotNetCrudApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Price precision for SQL Server decimal type
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            // Seed initial data
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Mechanical Keyboard",
                    Description = "Hot-swappable mechanical keyboard with RGB backlighting.",
                    Price = 89.99m,
                    Stock = 50,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 2,
                    Name = "Wireless Gaming Mouse",
                    Description = "Ergonomic gaming mouse with 26K DPI sensor.",
                    Price = 59.99m,
                    Stock = 120,
                    CreatedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 3,
                    Name = "UltraWide Monitor 34\"",
                    Description = "34-inch curved WQHD monitor with 144Hz refresh rate.",
                    Price = 349.99m,
                    Stock = 15,
                    CreatedAt = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 4,
                    Name = "Noise Cancelling Headphones",
                    Description = "Over-ear active noise cancelling Bluetooth headphones.",
                    Price = 199.99m,
                    Stock = 45,
                    CreatedAt = new DateTime(2026, 1, 4, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 5,
                    Name = "USB-C Dual Docking Station",
                    Description = "12-in-1 docking station with dual HDMI and power delivery.",
                    Price = 79.99m,
                    Stock = 80,
                    CreatedAt = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}
