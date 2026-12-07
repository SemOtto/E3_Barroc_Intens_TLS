using BarrocIntensTLS.Models;
using Microsoft.EntityFrameworkCore;

namespace BarrocIntensTLS.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Quote> Quotes { get; set; }
        public DbSet<QuoteItem> QuoteItems { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ContractItem> ContractItems { get; set; }
        public DbSet<Machine> Machines { get; set; }
        public DbSet<MaintenanceAppointment> MaintenanceAppointments { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<CreditAssessment> CreditAssessments { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        public DbSet<PurchaseRequest> PurchaseRequests { get; set; }
        public DbSet<PurchaseRequestItem> PurchaseRequestItems { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "server=localhost;port=3306;user=root;password=root;database=barroc_intens",
                ServerVersion.Parse("8.0.30")
            );

            optionsBuilder.UseSeeding((context, _) =>
                DatabaseSeeder.Seed((AppDbContext)context));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId);

            modelBuilder.Entity<QuoteItem>()
                .HasOne(q => q.Quote)
                .WithMany(q => q.QuoteItems)
                .HasForeignKey(q => q.QuoteId);

            modelBuilder.Entity<QuoteItem>()
                .HasOne(q => q.Product)
                .WithMany(p => p.QuoteItems)
                .HasForeignKey(q => q.ProductId);

            modelBuilder.Entity<ContractItem>()
                .HasOne(c => c.Contract)
                .WithMany(c => c.ContractItems)
                .HasForeignKey(c => c.ContractId);

            modelBuilder.Entity<ContractItem>()
                .HasOne(c => c.Product)
                .WithMany(p => p.ContractItems)
                .HasForeignKey(c => c.ProductId);

            modelBuilder.Entity<PurchaseRequestItem>()
                .HasOne(p => p.Request)
                .WithMany(r => r.PurchaseRequestItems)
                .HasForeignKey(p => p.RequestId);

            modelBuilder.Entity<PurchaseRequestItem>()
                .HasOne(p => p.Product)
                .WithMany(p => p.PurchaseRequestItems)
                .HasForeignKey(p => p.ProductId);

            modelBuilder.Entity<PurchaseRequest>()
                .HasOne(p => p.RequestedByEmployee)
                .WithMany(e => e.PurchaseRequests)
                .HasForeignKey(p => p.RequestedBy);

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<Machine>()
                .HasIndex(m => m.SerialNumber)
                .IsUnique();

            modelBuilder.Entity<Invoice>()
                .HasIndex(i => i.InvoiceNumber)
                .IsUnique();

            foreach (var relationship in modelBuilder.Model
                .GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}