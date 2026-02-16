using System.ComponentModel.DataAnnotations;

namespace BudgetPlanner.Models
{
    public class BudgetSettings
    {
        [Key]
        public int Id { get; set; }
        public decimal YearlyIncome { get; set; }
        public int YearlyWorkHours { get; set; }
    }
}
