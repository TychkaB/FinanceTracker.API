using FinanceTracker.API.Domain;
using Microsoft.EntityFrameworkCore;



namespace FinanceTracker.API.Infrastructure
{
    public class AppDbContext : DbContext
    {
        // Цей конструктор потрібен для Program.cs та DI
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Цей метод ми залишаємо як "запасний аеродром"
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=FinanceDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");
            }
        }

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Category> Categories { get; set; }
    }

}
