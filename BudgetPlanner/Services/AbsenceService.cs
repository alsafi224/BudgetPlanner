using BudgetPlanner.Models;
using System;

namespace BudgetPlanner.Services
{
    public class AbsenceService
    {
        private const decimal VABCap = 410000m;
        private const int HoursPerDay = 8; // Standard work day

        public (decimal Deduction, decimal Compensation) CalculateAbsenceEffect(AbsenceRecord absence, decimal yearlyIncome, int yearlyHours)
        {
            if (yearlyHours == 0) return (0, 0);

            decimal hourlyRate = yearlyIncome / yearlyHours;
            decimal deduction = hourlyRate * HoursPerDay;
            
            decimal compensationBase = deduction;

            if (absence.Type == AbsenceType.VAB)
            {
               // If income is above cap, compensation is calculated based on the cap
               if (yearlyIncome > VABCap)
               {
                   decimal cappedHourly = VABCap / yearlyHours;
                   compensationBase = cappedHourly * HoursPerDay;
               }
            }
            
            // Compensation is 80% of the base (actual or capped)
            decimal compensation = compensationBase * 0.8m;

            return (deduction, compensation);
        }
    }
}
