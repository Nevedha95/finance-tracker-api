using FinanceTracker.DomainEntitites.entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;
namespace FinanceTracker.Domain.Data
{
    public class AppDbContext : DbContext

    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDbContext()
        {
            
        }
        public DbSet<Budget> budgets { get; set; }
        public DbSet<User> users { get; set; }
        public DbSet<Expense> expenses { get; set; }
        public DbSet<Category> categories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
            modelBuilder.Entity<Expense>().Property(e => e.Amount).HasPrecision(18, 2);
        }

    }
}
