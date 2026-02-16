using Microsoft.EntityFrameworkCore;
using BudgetPlanner.Models;

namespace BudgetPlanner.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<AbsenceRecord> AbsenceRecords { get; set; }
        public DbSet<BudgetSettings> Settings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=BudgetPlanner;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Lön", Type = TransactionType.Income },
                new Category { Id = 2, Name = "Bidrag", Type = TransactionType.Income },
                new Category { Id = 3, Name = "Hobbyverksamhet", Type = TransactionType.Income },
                new Category { Id = 4, Name = "Mat", Type = TransactionType.Expense },
                new Category { Id = 5, Name = "Hus & drift", Type = TransactionType.Expense },
                new Category { Id = 6, Name = "Transport", Type = TransactionType.Expense },
                new Category { Id = 7, Name = "Fritid", Type = TransactionType.Expense },
                new Category { Id = 8, Name = "Barn", Type = TransactionType.Expense },
                new Category { Id = 9, Name = "Streaming-tjänster", Type = TransactionType.Expense },
                new Category { Id = 10, Name = "SaaS-produkter", Type = TransactionType.Expense },
                new Category { Id = 11, Name = "Engångsutgifter", Type = TransactionType.Expense }
            );
            
            // Seed settings - Default 160 hours/month * 12 ?? User said "Årsarbetstid (timmar)". 
            // 40h/week * 52 = 2080 roughly.
             modelBuilder.Entity<BudgetSettings>().HasData(
                new BudgetSettings { Id = 1, YearlyIncome = 300000, YearlyWorkHours = 2080 }
            );
        }
    }
}
