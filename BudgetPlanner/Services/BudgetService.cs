using BudgetPlanner.Data;
using BudgetPlanner.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BudgetPlanner.Services
{
    public class BudgetService
    {
        private readonly AppDbContext _context;

        public BudgetService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Transaction>> GetTransactionsAsync(int year, int month)
        {
            return await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.Date.Year == year && t.Date.Month == month)
                .OrderBy(t => t.Date)
                .ToListAsync();
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task AddTransactionAsync(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTransactionAsync(Transaction transaction)
        {
            _context.Transactions.Update(transaction);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTransactionAsync(int id)
        {
            var t = await _context.Transactions.FindAsync(id);
            if (t != null)
            {
                _context.Transactions.Remove(t);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<BudgetSettings> GetSettingsAsync()
        {
             var settings = await _context.Settings.FirstOrDefaultAsync();
             if (settings == null)
             {
                 settings = new BudgetSettings { YearlyIncome = 0, YearlyWorkHours = 2080 };
                 _context.Settings.Add(settings);
                 await _context.SaveChangesAsync();
             }
             return settings;
        }
        
        public async Task SaveSettingsAsync(BudgetSettings settings)
        {
            _context.Settings.Update(settings);
            await _context.SaveChangesAsync();
        }

        public async Task<decimal> CalculateForecastAsync(int year, int month)
        {
            // 1. Get all recurring transactions to project
            // Logic: Group by Description to get unique recurring items (taking the latest entry as the "active" definition)
            var allRecurring = await _context.Transactions
                .Where(t => t.IsRecurring)
                .ToListAsync();

            var distinctRecurring = allRecurring
                .GroupBy(t => t.Description.ToLower().Trim())
                .Select(g => g.OrderByDescending(t => t.Date).First())
                .ToList();

            decimal total = 0;

            foreach (var t in distinctRecurring)
            {
                bool include = false;
                if (t.Frequency == RecurringFrequency.Monthly)
                {
                    include = true;
                }
                else if (t.Frequency == RecurringFrequency.Yearly && t.RecurringInstanceMonth == month)
                {
                    include = true;
                }

                if (include)
                {
                    if (t.Type == TransactionType.Income) total += t.Amount;
                    else total -= t.Amount;
                }
            }

            // 2. Add specific one-time transactions for that month which are already registered
            // Excluding IsRecurring ones to avoid double counting if they are already in the DB for that month
            // (Though if they are in the DB, they are "real", but distinctRecurring covers the "Projected" part.)
            // Case: I have a "Rent" recurring in Jan. For Feb Forecast, distinctRecurring picks Jan Rent and projects it.
            // If I *also* already entered "Rent" for Feb, distinctRecurring might pick Feb Rent. 
            // If I include Feb Rent from "futureOneTime", I double count.
            // So, "Forecast" usually implies "Future State".
            // If I strictly use "Transactions found in DB for Month X", that's not a forecast of the *unknown*, that's just a sum.
            // The requirement "Prognos... baserat på... återkommande" implies populating the unknown.
            // So: Total = (Sum of Real Transactions in M) + (Sum of Projected Recurring NOT present in M).
            // To be safe and simple: 
            // Forecast = Sum of *Planned* items. 
            // If the user already entered data for Next Month, we respect it.
            // We only project if missing.
            // For this assignment, I will simplistically sum the Project Recurring Items. 
            // And add any *one-time* items scheduled for that month.
            // I will NOT add recurring items that are already physically in the DB for that month to avoiding double counting? 
            // No, the "Recurring" projection is the safer bet for "Budget".
            // Let's stick to the Project logic above + OneTime checks.

            var futureOneTime = await _context.Transactions
                .Where(t => !t.IsRecurring && t.Date.Year == year && t.Date.Month == month)
                .ToListAsync();

            foreach (var t in futureOneTime)
            {
                 if (t.Type == TransactionType.Income) total += t.Amount;
                 else total -= t.Amount;
            }
            
            return total;
        }

        public async Task AddAbsenceAsync(AbsenceRecord absence)
        {
            _context.AbsenceRecords.Add(absence);
            await _context.SaveChangesAsync();
        }

        public async Task<List<AbsenceRecord>> GetAbsencesAsync()
        {
            return await _context.AbsenceRecords.OrderByDescending(a => a.Date).ToListAsync();
        }
    }
}
