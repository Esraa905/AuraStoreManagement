using System.Windows;
using AuraStoreManagement.Models;
using AuraStoreManagement.ViewModels;

namespace AuraStoreManagement.Views
{
    public partial class DashboardWindow : Window
    {
        private DashboardViewModel _viewModel;

        public DashboardWindow(User currentUser)
        {
            InitializeComponent();
            _viewModel = new DashboardViewModel(currentUser);
            DataContext = _viewModel;

            // ========== أزرار التنقل في الـ Sidebar ==========
            DashboardBtn.Click += (s, e) => { /* Already on Dashboard */ };
            PosBtn.Click += (s, e) => OpenPosWindow();
            InventoryBtn.Click += (s, e) => OpenInventoryWindow();
            HistoryBtn.Click += (s, e) => OpenHistoryWindow();
            SignOutBtn.Click += (s, e) => SignOut();

            // بيانات الشاشة
            RecentTransactionsList.ItemsSource = _viewModel.RecentTransactions;
        }

        private void OpenPosWindow()
        {
            var posWindow = new PosWindow(_viewModel.UserName);
            posWindow.Show();
            this.Close();
        }

        private void OpenInventoryWindow()
        {
            if (_viewModel.UserRole != "Admin")
            {
                MessageBox.Show("Only Admin can access Inventory!", "Access Denied",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var inventoryWindow = new InventoryWindow();
            inventoryWindow.Show();
            this.Close();
        }

        private void OpenHistoryWindow()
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