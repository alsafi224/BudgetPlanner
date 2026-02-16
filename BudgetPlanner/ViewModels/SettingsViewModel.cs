using BudgetPlanner.Core;
using BudgetPlanner.Services;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BudgetPlanner.ViewModels
{
    public class SettingsViewModel : ViewModelBase
    {
        private readonly BudgetService _budgetService;
        
        private decimal _yearlyIncome;
        public decimal YearlyIncome
        {
            get => _yearlyIncome;
            set => SetProperty(ref _yearlyIncome, value);
        }
        
        private int _yearlyWorkHours;
        public int YearlyWorkHours
        {
            get => _yearlyWorkHours;
            set => SetProperty(ref _yearlyWorkHours, value);
        }

        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }

        public SettingsViewModel(BudgetService budgetService)
        {
            _budgetService = budgetService;
            LoadCommand = new RelayCommand(async _ => await Load());
            SaveCommand = new RelayCommand(async _ => await Save());
            
            LoadCommand.Execute(null);
        }

        private async Task Load()
        {
            var settings = await _budgetService.GetSettingsAsync();
            YearlyIncome = settings.YearlyIncome;
            YearlyWorkHours = settings.YearlyWorkHours;
        }
        
        private async Task Save()
        {
            var settings = await _budgetService.GetSettingsAsync();
            settings.YearlyIncome = YearlyIncome;
            settings.YearlyWorkHours = YearlyWorkHours;
            await _budgetService.SaveSettingsAsync(settings);
        }
    }
}
