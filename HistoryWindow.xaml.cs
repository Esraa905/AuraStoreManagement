using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraStoreManagement.Models;
using AuraStoreManagement.ViewModels;

namespace AuraStoreManagement.Views
{
    public partial class HistoryWindow : Window
    {
        private HistoryViewModel _viewModel;

        public HistoryWindow()
        {
            InitializeComponent();
            _viewModel = new HistoryViewModel();
            DataContext = _viewModel;

            Loaded += HistoryWindow_Loaded;

            // Sidebar Navigation
            DashboardBtn.Click += (s, e) => NavigateToDashboard();
            PosBtn.Click += (s, e) => NavigateToPos();
            InventoryBtn.Click += (s, e) => NavigateToInventory();
            SignOutBtn.Click += (s, e) => SignOut();
        }

        private void NavigateToDashboard()
        {
            var dashboard = new DashboardWindow(new User { Username = "Admin", Role = "Admin" });
            dashboard.Show();
            this.Close();
        }

        private void NavigateToPos()
        {
            var posWindow = new PosWindow("Admin");
            posWindow.Show();
            this.Close();
        }

        private void NavigateToInventory()
        {
            var inventoryWindow = new InventoryWindow();
            inventoryWindow.Show();
            this.Close();
        }

        private void SignOut()
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void HistoryWindow_Loaded(object sender, RoutedEventArgs e)
        {
            _viewModel.PropertyChanged += (s, args) =>
            {
                if (args.PropertyName == nameof(_viewModel.TotalRevenue))
                    TotalRevenueText.Text = $"Total Revenue: ${_viewModel.TotalRevenue:F2}";
            };
        }
    }
}