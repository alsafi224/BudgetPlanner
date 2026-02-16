using System;
using System.ComponentModel.DataAnnotations;

namespace BudgetPlanner.Models
{
    public enum AbsenceType
    {
        Sick,
        VAB
    }

    public class AbsenceRecord
    {
        [Key]
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public AbsenceType Type { get; set; }
    }
}
