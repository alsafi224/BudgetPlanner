using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetPlanner.Models
{
    public enum TransactionType
    {
        Income,
        Expense
    }

    public enum RecurringFrequency
    {
        None,
        Monthly,
        Yearly
    }

    public class Transaction
    {
        [Key]
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }
        
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        public bool IsRecurring { get; set; }
        public RecurringFrequency Frequency { get; set; }
        public int? RecurringInstanceMonth { get; set; } // For Yearly recurrence
    }
}
