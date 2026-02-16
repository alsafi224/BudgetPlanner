namespace BudgetPlanner.Services
{
    public class SalaryCalculatorService
    {
        public decimal CalculateHourlyRate(decimal yearlyIncome, int yearlyHours)
        {
            if (yearlyHours == 0) return 0;
            return yearlyIncome / yearlyHours;
        }

        public decimal CalculateMonthlySalary(decimal yearlyIncome)
        {
            return yearlyIncome / 12;
        }
    }
}
