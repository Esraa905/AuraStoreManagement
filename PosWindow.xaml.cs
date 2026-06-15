using System.Linq;
using System.Windows;
using AuraStoreManagement.Models;
using AuraStoreManagement.ViewModels;

namespace AuraStoreManagement.Views
{
    public partial class PosWindow : Window
    {
        private PosViewModel _viewModel;
        private string _cashierName;

        public PosWindow(string cashierName)
        {
            InitializeComponent();

            _cashierName = cashierName;
            _viewModel = new PosViewModel(cashierName);
            DataContext = _viewModel;

            Loaded += PosWindow_Loaded;
        }

        private void PosWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // ========== تم التعليق على أسطر ربط البيانات لأن الـ XAML فيه Binding مباشر ==========
            // ProductsList.ItemsSource = _viewModel.Products;
            // CartList.ItemsSource = _viewModel.Cart;
            // SearchBox.TextChanged += (s, args) => _viewModel.SearchTerm = SearchBox.Text;
            // ===================================================================================

            // أزرار السلة والبيع
            ClearCartBtn.Click += (s, args) =>
            {
                _viewModel.ClearCartCommand.Execute(null);
            };

            CompleteSaleBtn.Click += (s, args) =>
            {
                _viewModel.CompleteSaleCommand.Execute(null);
            };

            // طريقة الدفع
            CashRadio.Checked += (s, args) =>
            {
                _viewModel.SelectedPaymentMethod = "Cash";
            };

            VisaRadio.Checked += (s, args) =>
            {
                _viewModel.SelectedPaymentMethod = "Visa";
            };

            // ========== أزرار التنقل في الـ Sidebar ==========
            DashboardBtn.Click += (s, args) => NavigateToDashboard();
            InventoryBtn.Click += (s, args) => NavigateToInventory();
            HistoryBtn.Click += (s, args) => NavigateToHistory();
            SignOutBtn.Click += (s, args) => SignOut();
        }

        private void NavigateToDashboard()
        {
            var user = new User { Username = _cashierName, Role = "Cashier" };
            var dashboard = new DashboardWindow(user);
            dashboard.Show();
            this.Close();
        }

        private void NavigateToInventory()
        {
            MessageBox.Show("Inventory access requires Admin privileges. Please login as Admin.",
                "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void NavigateToHistory()
        {
            var historyWindow = new HistoryWindow();
            historyWindow.Show();
            this.Close();
        }

        private void SignOut()
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}