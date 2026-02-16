using BudgetPlanner.Core;
using BudgetPlanner.Services;
using BudgetPlanner.Models;
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BudgetPlanner.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly BudgetService _budgetService;
        private readonly SalaryCalculatorService _salaryService;

        private decimal _currentMonthBalance;
        public decimal CurrentMonthBalance
        {
            get => _currentMonthBalance;
            set => SetProperty(ref _currentMonthBalance, value);
        }

        private decimal _monthlySalary;
        public decimal MonthlySalary
        {
            get => _monthlySalary;
            set => SetProperty(ref _monthlySalary, value);
        }

        private decimal _forecastAmount;
        public decimal ForecastAmount
        {
            get => _forecastAmount;
            set => SetProperty(ref _forecastAmount, value);
        }
        
        private string _forecastMonthName;
        public string ForecastMonthName
        {
            get => _forecastMonthName;
            set => SetProperty(ref _forecastMonthName, value);
        }

        public ICommand LoadDataCommand { get; }

        public DashboardViewModel(BudgetService budgetService, SalaryCalculatorService salaryService)
        {
            _budgetService = budgetService;
            _salaryService = salaryService;
            LoadDataCommand = new RelayCommand(async _ => await LoadData());
            LoadDataCommand.Execute(null);
        }

        private async Task LoadData()
        {
            var now = DateTime.Now;
            var settings = await _budgetService.GetSettingsAsync();
            
            MonthlySalary = _salaryService.CalculateMonthlySalary(settings.YearlyIncome);
            
            var nextMonth = now.AddMonths(1);
            ForecastMonthName = nextMonth.ToString("MMMM yyyy");
            ForecastAmount = await _budgetService.CalculateForecastAsync(nextMonth.Year, nextMonth.Month);

            var transactions = await _budgetService.GetTransactionsAsync(now.Year, now.Month);
            decimal balance = MonthlySalary;
             foreach (var t in transactions)
            {
                if (t.Type == TransactionType.Income) balance += t.Amount;
                else balance -= t.Amount;
            }
            
            CurrentMonthBalance = balance;
        }
    }
}
