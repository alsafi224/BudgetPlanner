using BudgetPlanner.Core;
using BudgetPlanner.Services;
using BudgetPlanner.Models;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Linq;

namespace BudgetPlanner.ViewModels
{
    public class TransactionsViewModel : ViewModelBase
    {
        private readonly BudgetService _budgetService;

        private ObservableCollection<Transaction> _transactions;
        public ObservableCollection<Transaction> Transactions
        {
            get => _transactions;
            set => SetProperty(ref _transactions, value);
        }

        private ObservableCollection<Category> _categories;
        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        private Transaction _selectedTransaction;
        public Transaction SelectedTransaction
        {
            get => _selectedTransaction;
            set => SetProperty(ref _selectedTransaction, value);
        }
        
        private string _newDescription;
        public string NewDescription
        {
            get => _newDescription;
            set => SetProperty(ref _newDescription, value);
        }
        
        private decimal _newAmount;
        public decimal NewAmount
        {
            get => _newAmount;
            set => SetProperty(ref _newAmount, value);
        }
        
        private Category _selectedCategory;
        public Category SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }
        
        private TransactionType _selectedType;
        public TransactionType SelectedType
        {
            get => _selectedType;
            set => SetProperty(ref _selectedType, value);
        }
        
        private bool _isRecurring;
        public bool IsRecurring
        {
            get => _isRecurring;
            set => SetProperty(ref _isRecurring, value);
        }
        
        private RecurringFrequency _selectedFrequency;
        public RecurringFrequency SelectedFrequency
        {
            get => _selectedFrequency;
            set => SetProperty(ref _selectedFrequency, value);
        }
        
        private DateTime _selectedDate;
        public DateTime SelectedDate
        {
             get => _selectedDate;
             set => SetProperty(ref _selectedDate, value);
        }
        
        public ObservableCollection<RecurringFrequency> Frequencies { get; } = new(Enum.GetValues<RecurringFrequency>());
        public ObservableCollection<TransactionType> Types { get; } = new(Enum.GetValues<TransactionType>());

        public ICommand LoadDataCommand { get; }
        public ICommand AddTransactionCommand { get; }
        public ICommand DeleteTransactionCommand { get; }

        public TransactionsViewModel(BudgetService budgetService)
        {
            _budgetService = budgetService;
            Transactions = new ObservableCollection<Transaction>();
            Categories = new ObservableCollection<Category>();
            SelectedDate = DateTime.Today;

            LoadDataCommand = new RelayCommand(async _ => await LoadData());
            AddTransactionCommand = new RelayCommand(async _ => await AddTransaction());
            DeleteTransactionCommand = new RelayCommand(async p => await DeleteTransaction(p as Transaction));
            
            LoadDataCommand.Execute(null);
        }

        private async Task LoadData()
        {
            var cats = await _budgetService.GetCategoriesAsync();
            Categories.Clear();
            foreach(var c in cats) Categories.Add(c);

            await LoadTransactions();
        }

        private async Task LoadTransactions()
        {
             var trans = await _budgetService.GetTransactionsAsync(DateTime.Today.Year, DateTime.Today.Month);
             Transactions.Clear();
             foreach(var t in trans) Transactions.Add(t);
        }

        private async Task AddTransaction()
        {
            if (string.IsNullOrWhiteSpace(NewDescription) || SelectedCategory == null) return;

            var t = new Transaction
            {
                Description = NewDescription,
                Amount = NewAmount,
                Date = SelectedDate,
                Type = SelectedType,
                CategoryId = SelectedCategory.Id,
                IsRecurring = IsRecurring,
                Frequency = SelectedFrequency,
                RecurringInstanceMonth = SelectedFrequency == RecurringFrequency.Yearly ? SelectedDate.Month : null
            };

            await _budgetService.AddTransactionAsync(t);
            await LoadTransactions();
            
            // Reset fields
            NewDescription = "";
            NewAmount = 0;
            IsRecurring = false;
        }

        private async Task DeleteTransaction(Transaction t)
        {
            if (t == null) return;
            await _budgetService.DeleteTransactionAsync(t.Id);
            Transactions.Remove(t);
        }
    }
}
