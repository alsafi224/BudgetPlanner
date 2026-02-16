using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BudgetPlanner.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public TransactionType Type { get; set; } // Helps filter categories by type
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
