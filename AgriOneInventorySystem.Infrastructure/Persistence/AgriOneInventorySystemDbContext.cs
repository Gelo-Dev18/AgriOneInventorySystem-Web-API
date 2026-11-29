using AgriOneInventorySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Infrastructure.Persistence
{
    public class AgriOneInventorySystemDbContext : DbContext
    {
        public AgriOneInventorySystemDbContext(DbContextOptions<AgriOneInventorySystemDbContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<StockBatch> StockBatches { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        public DbSet<Sales> Sales { get; set; }
        public DbSet<Expense> Expenses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //For Category and Supplier
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Supplier)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.NoAction);

            //For StockBatches
            modelBuilder.Entity<StockBatch>()
                .HasOne(sb => sb.Product)
                .WithMany(p => p.StockBatches)
                .HasForeignKey(sb => sb.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

            //For StockMovement
            modelBuilder.Entity<StockMovement>()
                .HasOne(sm => sm.StockBatch)
                .WithMany(sb => sb.StockMovements)
                .HasForeignKey(sm => sm.StockBatchId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StockMovement>()
               .HasOne(sm => sm.Product)
               .WithMany(p => p.StockMovements)
               .HasForeignKey(sm => sm.ProductId)
               .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StockMovement>()
               .HasOne(sm => sm.Sales)
               .WithMany(s => s.StockMovements)
               .HasForeignKey(sm => sm.ReferenceId)
               .OnDelete(DeleteBehavior.NoAction);

            //Sales 
            modelBuilder.Entity<Sales>()
                .HasOne(s => s.Product)
                .WithMany(p => p.Sales)
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Expense>(entity =>
            {
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Notes).HasMaxLength(500);

                // ifi-filter at ig-group ang gastos ayon sa petsa at category
                entity.HasIndex(e => new { e.Date, e.Category });
            });

            modelBuilder.Entity<Product>(e =>
            {
                e.Property(p => p.KgPerSack).HasPrecision(18, 2).HasDefaultValue(50m);
                e.Property(p => p.PricePerKg).HasPrecision(18, 2);

                // Per-sack prices. Wala pa itong precision dati, kaya idinagdag ko na rin.
                e.Property(p => p.UnitPrice).HasPrecision(18, 2);
                e.Property(p => p.DealerPrice).HasPrecision(18, 2);
                e.Property(p => p.SRP).HasPrecision(18, 2);
            });

            modelBuilder.Entity<StockBatch>(e =>
            {
                e.Property(b => b.QuantityReceived).HasPrecision(18, 2);
                e.Property(b => b.QuantityRemaining).HasPrecision(18, 2);
            });

            modelBuilder.Entity<StockMovement>()
                .Property(m => m.Quantity).HasPrecision(18, 2);

            modelBuilder.Entity<Sales>(e =>
            {
                e.Property(s => s.QuantitySold).HasPrecision(18, 2);
                e.Property(s => s.PriceAtSaleTime).HasPrecision(18, 4);   // effective price per kilo
                e.Property(s => s.TotalAmount).HasPrecision(18, 2);
            });

        }


    }
}
