using BudgetPlanner.Core;
using BudgetPlanner.Services;
using BudgetPlanner.Models;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BudgetPlanner.ViewModels
{
    public class AbsenceViewModel : ViewModelBase
    {
        private readonly BudgetService _budgetService;
        private readonly AbsenceService _absenceService;
        
        private DateTime _selectedDate = DateTime.Today;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set => SetProperty(ref _selectedDate, value);
        }
        
        private AbsenceType _selectedType;
        public AbsenceType SelectedType
        {
            get => _selectedType;
            set => SetProperty(ref _selectedType, value);
        }
        
        private ObservableCollection<AbsenceRecord> _absenceHistory = new();
        public ObservableCollection<AbsenceRecord> AbsenceHistory
        {
            get => _absenceHistory;
            set => SetProperty(ref _absenceHistory, value);
        }
        
        private string _calculationResult;
        public string CalculationResult
        {
            get => _calculationResult;
            set => SetProperty(ref _calculationResult, value);
        }

        public ObservableCollection<AbsenceType> Types { get; } = new(Enum.GetValues<AbsenceType>());

        public ICommand LoadHistoryCommand { get; }
        public ICommand RegisterAbsenceCommand { get; }

        public AbsenceViewModel(BudgetService budgetService, AbsenceService absenceService)
        {
            _budgetService = budgetService;
            _absenceService = absenceService;
            
            LoadHistoryCommand = new RelayCommand(async _ => await LoadHistory());
            RegisterAbsenceCommand = new RelayCommand(async _ => await RegisterAbsence());
            
            LoadHistoryCommand.Execute(null);
        }

        private async Task LoadHistory()
        {
            var list = await _budgetService.GetAbsencesAsync();
            AbsenceHistory.Clear();
            foreach(var a in list) AbsenceHistory.Add(a);
        }

        private async Task RegisterAbsence()
        {
            var rec = new AbsenceRecord { Date = SelectedDate, Type = SelectedType };
            await _budgetService.AddAbsenceAsync(rec);
            
            // Calculate effect to show user immediate feedback
            var settings = await _budgetService.GetSettingsAsync();
            var (deduction, compensation) = _absenceService.CalculateAbsenceEffect(rec, settings.YearlyIncome, settings.YearlyWorkHours);
            var net = compensation - deduction;
            
            CalculationResult = $"Registrerad: {SelectedType}. Avdrag: -{deduction:C0}, Ersättning: +{compensation:C0}. Netto: {net:C0}";
            
            await LoadHistory();
        }
    }
}
