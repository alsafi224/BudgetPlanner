using BudgetPlanner.Core;
using BudgetPlanner.Services;
using BudgetPlanner.ViewModels;
using System;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Input;

namespace BudgetPlanner.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private object _currentViewModel;

        public object CurrentViewModel
        {
            get => _currentViewModel;
            set => SetProperty(ref _currentViewModel, value);
        }

        public ICommand NavigateToDashboardCommand { get; }
        public ICommand NavigateToTransactionsCommand { get; }
        public ICommand NavigateToSettingsCommand { get; }
        public ICommand NavigateToAbsenceCommand { get; }

        public MainViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            
            NavigateToDashboardCommand = new RelayCommand(_ => NavigateToDashboard());
            NavigateToTransactionsCommand = new RelayCommand(_ => NavigateToTransactions());
            NavigateToSettingsCommand = new RelayCommand(_ => NavigateToSettings());
            NavigateToAbsenceCommand = new RelayCommand(_ => NavigateToAbsence());

            // Default view
            NavigateToDashboard();
        }

        private void NavigateToDashboard()
        {
            CurrentViewModel = _serviceProvider.GetRequiredService<DashboardViewModel>();
        }

        private void NavigateToTransactions()
        {
            CurrentViewModel = _serviceProvider.GetRequiredService<TransactionsViewModel>();
        }

        private void NavigateToSettings()
        {
            CurrentViewModel = _serviceProvider.GetRequiredService<SettingsViewModel>();
        }
        
        private void NavigateToAbsence()
        {
            CurrentViewModel = _serviceProvider.GetRequiredService<AbsenceViewModel>();
        }
    }
}
