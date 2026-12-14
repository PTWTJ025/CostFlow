using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CostFlow.Models;

namespace CostFlow.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ProductPrice> ProductPrices { get; set; }
        
        // New tracking system tables
        public DbSet<Report> Reports { get; set; }
        public DbSet<OrderTrackingMaster> OrderTrackingMasters { get; set; }
        public DbSet<WeeklyPlan> WeeklyPlans { get; set; }
        public DbSet<WeeklyPlanDetail> WeeklyPlanDetails { get; set; }
        public DbSet<MonthlyOrderAction> MonthlyOrderActions { get; set; }

        // Stock system tables
        public DbSet<StockItem> StockItems { get; set; }
        public DbSet<StockGroupItem> StockGroups { get; set; }
        public DbSet<ItemMapping> ItemMappings { get; set; }
        public DbSet<StockLog> StockLogs { get; set; }

        // Central notification system
        public DbSet<AppNotification> Notifications { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // Identity tables

            // Unique index on EmployeeCode
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.EmployeeCode)
                .IsUnique();

            // Unique index on ReportName
            builder.Entity<Report>()
                .HasIndex(r => r.ReportName)
                .IsUnique();

            // Report -> OrderTrackingMaster (1-to-many)
            builder.Entity<OrderTrackingMaster>()
                .HasOne(o => o.Report)
                .WithMany(r => r.Orders)
                .HasForeignKey(o => o.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            // Report -> WeeklyPlan (1-to-many)
            builder.Entity<WeeklyPlan>()
                .HasOne(w => w.Report)
                .WithMany(r => r.WeeklyPlans)
                .HasForeignKey(w => w.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            // WeeklyPlan -> WeeklyPlanDetail (1-to-many)
            builder.Entity<WeeklyPlanDetail>()
                .HasOne(d => d.WeeklyPlan)
                .WithMany(w => w.Details)
                .HasForeignKey(d => d.WeeklyPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            // WeeklyPlanDetail -> OrderTrackingMaster (many-to-1, optional)
            builder.Entity<WeeklyPlanDetail>()
                .HasOne(d => d.MatchedOrder)
                .WithMany(o => o.MatchedInWeeklyPlans)
                .HasForeignKey(d => d.MatchedOrderId)
                .OnDelete(DeleteBehavior.SetNull);

            // MonthlyOrderAction -> OrderTrackingMaster (many-to-1)
            builder.Entity<MonthlyOrderAction>()
                .HasOne(m => m.OrderTrackingMaster)
                .WithMany()
                .HasForeignKey(m => m.OrderTrackingMasterId)
                .OnDelete(DeleteBehavior.Cascade);

            // Stock System Indexes
            builder.Entity<StockItem>()
                .HasIndex(s => s.ProductCode)
                .IsUnique();

            builder.Entity<StockGroupItem>()
                .HasIndex(g => g.Name)
                .IsUnique();

            builder.Entity<ItemMapping>()
                .HasIndex(m => m.OrderName)
                .IsUnique();

            // ProductPrice Decimals (18, 2)
            builder.Entity<ProductPrice>(p =>
            {
                p.Property(x => x.PricePerUnit).HasPrecision(18, 2);
                p.Property(x => x.TotalValue).HasPrecision(18, 2);
                p.Property(x => x.TotalQty).HasPrecision(18, 2);
            });

            // StockItem Decimals (18, 2)
            builder.Entity<StockItem>(s =>
            {
                s.Property(x => x.InitialStock).HasPrecision(18, 2);
                s.Property(x => x.Quantity).HasPrecision(18, 2);
                s.Property(x => x.MinStock).HasPrecision(18, 2);
                s.Property(x => x.MaxStock).HasPrecision(18, 2);
            });

            // StockLog Decimals (18, 2)
            builder.Entity<StockLog>(l =>
            {
                l.Property(x => x.QuantityChanged).HasPrecision(18, 2);
            });

            // MonthlyOrderAction Decimals (18, 2)
            builder.Entity<MonthlyOrderAction>(m =>
            {
                m.Property(x => x.ActionPrice).HasPrecision(18, 2);
            });
        }
    }
}
