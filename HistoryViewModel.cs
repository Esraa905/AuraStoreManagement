using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using AuraStoreManagement.Models;

namespace AuraStoreManagement.ViewModels
{
    public class HistoryViewModel : BaseViewModel
    {
        private ObservableCollection<Transaction> _transactions;
        private ObservableCollection<TransactionItem> _selectedTransactionItems;
        private Transaction _selectedTransaction;
        private string _searchTerm;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private bool _showDetails;
        private decimal _totalRevenue;
        private bool _isLoading;
        private string _errorMessage;

        public HistoryViewModel()
        {
            _transactions = new ObservableCollection<Transaction>();
            _selectedTransactionItems = new ObservableCollection<TransactionItem>();

            LoadTransactionsCommand = new RelayCommand(_ => LoadTransactions());
            ViewDetailsCommand = new RelayCommand(ViewDetails);
            CloseDetailsCommand = new RelayCommand(_ => CloseDetails());
            SearchCommand = new RelayCommand(_ => LoadTransactions());
            ClearFiltersCommand = new RelayCommand(_ => ClearFilters());

            StartDate = DateTime.Today.AddDays(-30);
            EndDate = DateTime.Today;
            LoadTransactions();
        }

        public ICommand LoadTransactionsCommand { get; }
        public ICommand ViewDetailsCommand { get; }
        public ICommand CloseDetailsCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ClearFiltersCommand { get; }

        public ObservableCollection<Transaction> Transactions
        {
            get => _transactions;
            set => SetProperty(ref _transactions, value);
        }

        public ObservableCollection<TransactionItem> SelectedTransactionItems
        {
            get => _selectedTransactionItems;
            set => SetProperty(ref _selectedTransactionItems, value);
        }

        public Transaction SelectedTransaction
        {
            get => _selectedTransaction;
            set => SetProperty(ref _selectedTransaction, value);
        }

        public string SearchTerm
        {
            get => _searchTerm;
            set
            {
                if (SetProperty(ref _searchTerm, value))
                    LoadTransactions();
            }
        }

        public DateTime? StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        public bool ShowDetails
        {
            get => _showDetails;
            set => SetProperty(ref _showDetails, value);
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set => SetProperty(ref _totalRevenue, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public string TotalRevenueDisplay => $"Total Revenue: ${TotalRevenue:F2}";

        public void LoadTransactions()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                using (var context = new AppDbContext())
                {
                    var query = context.Transactions.AsQueryable();

                    if (StartDate.HasValue)
                    {
                        var startDate = StartDate.Value.Date;
                        query = query.Where(t => t.TransactionDate >= startDate);
                    }

                    if (EndDate.HasValue)
                    {
                        var endDate = EndDate.Value.Date.AddDays(1);
                        query = query.Where(t => t.TransactionDate < endDate);
                    }

                    if (!string.IsNullOrWhiteSpace(SearchTerm))
                    {
                        string search = SearchTerm.Trim().ToLower();
                        query = query.Where(t =>
                            t.TransactionNumber.ToLower().Contains(search) ||
                            t.CashierName.ToLower().Contains(search));
                    }

                    var transactions = query
                        .OrderByDescending(t => t.TransactionDate)
                        .ToList();

                    Transactions = new ObservableCollection<Transaction>(transactions);
                    TotalRevenue = transactions.Sum(t => t.Total);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error loading transactions: {ex.Message}";
                System.Windows.MessageBox.Show(ErrorMessage, "Database Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        public void LoadTransactionItems(int transactionId)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var items = context.TransactionItems
                        .Where(i => i.TransactionId == transactionId)
                        .ToList();
                    SelectedTransactionItems = new ObservableCollection<TransactionItem>(items);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading transaction items: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void ViewDetails(object param)
        {
            var transaction = param as Transaction;
            if (transaction != null)
            {
                SelectedTransaction = transaction;
                LoadTransactionItems(transaction.Id);
                ShowDetails = true;
            }
        }

        private void CloseDetails()
        {
            ShowDetails = false;
            SelectedTransaction = null;
            SelectedTransactionItems?.Clear();
        }

        private void ClearFilters()
        {
            // مسح جميع الفلاتر
            SearchTerm = string.Empty;
            StartDate = DateTime.Today.AddDays(-30);
            EndDate = DateTime.Today;

            // إعادة تحميل جميع المعاملات
            LoadTransactions();
        }
    }
}