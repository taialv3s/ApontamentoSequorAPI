using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApontamentoAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ApontamentoAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<OrderEntity> Orders => Set<OrderEntity>();
        public DbSet<ProductEntity> Products => Set<ProductEntity>();
        public DbSet<MaterialEntity> Materials => Set<MaterialEntity>();
        public DbSet<ProductionEntity> Productions => Set<ProductionEntity>();
        public DbSet<UserEntity> Users => Set<UserEntity>();
        public DbSet<ProductMaterialEntity> ProductMaterials => Set<ProductMaterialEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderEntity>(e =>
        {
            e.ToTable("Order");
            e.HasKey(x => x.Order);
            e.Property(x => x.Order).HasMaxLength(50);
            e.Property(x => x.Quantity).HasColumnType("numeric(18,2)");
            e.Property(x => x.ProductCode).HasMaxLength(50);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductCode);
        });

        modelBuilder.Entity<ProductEntity>(e =>
        {
            e.ToTable("Product");
            e.HasKey(x => x.ProductCode);
            e.Property(x => x.ProductCode).HasMaxLength(50);
            e.Property(x => x.ProductDescription).HasMaxLength(50);
            e.Property(x => x.Image).HasMaxLength(500);
            e.Property(x => x.CycleTime).HasColumnType("numeric(18,2)");
        });

        modelBuilder.Entity<MaterialEntity>(e =>
        {
            e.ToTable("Material");
            e.HasKey(x => x.MaterialCode);
            e.Property(x => x.MaterialCode).HasMaxLength(50);
            e.Property(x => x.MaterialDescription).HasMaxLength(500);
        });

        modelBuilder.Entity<ProductMaterialEntity>(e =>
        {
            e.ToTable("ProductMaterial");
            e.HasKey(x => new { x.ProductCode, x.MaterialCode });
            e.Property(x => x.ProductCode).HasMaxLength(50);
            e.Property(x => x.MaterialCode).HasMaxLength(50);
            e.HasOne(x => x.Product).WithMany(p => p.ProductMaterials).HasForeignKey(x => x.ProductCode);
            e.HasOne(x => x.Material).WithMany().HasForeignKey(x => x.MaterialCode);
        });

        modelBuilder.Entity<UserEntity>(e =>
        {
            e.ToTable("User");
            e.HasKey(x => x.Email);
            e.Property(x => x.Email).HasMaxLength(100);
            e.Property(x => x.Name).HasMaxLength(50);
            e.Property(x => x.InitialDate).HasColumnType("datetime2(0)");
            e.Property(x => x.EndDate).HasColumnType("datetime2(0)");
        });

        modelBuilder.Entity<ProductionEntity>(e =>
        {
            e.ToTable("Production");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedOnAdd();
            e.Property(x => x.Email).HasMaxLength(100);
            e.Property(x => x.Order).HasMaxLength(50);
            e.Property(x => x.Quantity).HasColumnType("numeric(18,2)");
            e.Property(x => x.MaterialCode).HasMaxLength(50);
            e.Property(x => x.CycleTime).HasColumnType("numeric(18,2)");
            e.Property(x => x.Date).HasColumnType("datetime2(0)");
            e.HasIndex(x => new { x.Email, x.Order, x.Date });
            e.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.Email)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.OrderEntity)
                .WithMany()
                .HasForeignKey(x => x.Order)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Material)
                .WithMany()
                .HasForeignKey(x => x.MaterialCode)
                .OnDelete(DeleteBehavior.Restrict);
        });
        }
        

    }
}