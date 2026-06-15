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
    public partial class InventoryWindow : Window
    {
        private InventoryViewModel _viewModel;
        private int _editingProductId = 0;
        private User _currentUser;

        public InventoryWindow(User currentUser = null)
        {
            InitializeComponent();
            _currentUser = currentUser ?? new User { Username = "Admin", Role = "Admin" };
            _viewModel = new InventoryViewModel();
            _viewModel.CurrentUser = _currentUser;
            DataContext = _viewModel;

            Loaded += InventoryWindow_Loaded;

            SaveBtn.Click += SaveProduct;
            CancelBtn.Click += CancelEdit;

            // تم حذف SearchBox.TextChanged لأن الـ XAML فيه Binding مباشر
            // SearchBox.TextChanged += (s, e) => _viewModel.SearchTerm = SearchBox.Text;

            DashboardBtn.Click += (s, e) => NavigateToDashboard();
            PosBtn.Click += (s, e) => NavigateToPos();
            HistoryBtn.Click += (s, e) => NavigateToHistory();
            SignOutBtn.Click += (s, e) => SignOut();

            // Simple button click handler
            this.Loaded += (s, e) => RefreshProductButtons();
            this.AddHandler(Button.ClickEvent, new RoutedEventHandler(OnAnyButtonClick));
        }

        private void NavigateToDashboard()
        {
            var dashboard = new DashboardWindow(_currentUser);
            dashboard.Show();
            this.Close();
        }

        private void NavigateToPos()
        {
            var posWindow = new PosWindow(_currentUser.Username);
            posWindow.Show();
            this.Close();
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

        private void InventoryWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // تم حذف LoadProducts() و ProductsList.ItemsSource لأن الـ XAML فيه Binding
            UpdateStats();

            _viewModel.PropertyChanged += (s, args) =>
            {
                if (args.PropertyName == nameof(_viewModel.Products))
                    UpdateStats();
                if (args.PropertyName == nameof(_viewModel.ErrorMessage))
                    ShowError(_viewModel.ErrorMessage);
                if (args.PropertyName == nameof(_viewModel.SuccessMessage))
                    ShowSuccess(_viewModel.SuccessMessage);
            };
        }

        private void RefreshProductButtons()
        {
            var products = _viewModel.Products;
            if (products == null) return;

            foreach (var product in products)
            {
                var container = ProductsList.ItemContainerGenerator.ContainerFromItem(product) as FrameworkElement;
                if (container != null)
                {
                    var editBtn = FindVisualChild<Button>(container, "EditBtn");
                    var deleteBtn = FindVisualChild<Button>(container, "DeleteBtn");
                    if (editBtn != null) editBtn.Tag = product;
                    if (deleteBtn != null) deleteBtn.Tag = product;
                }
            }
        }

        private void OnAnyButtonClick(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is Button btn)
            {
                if (btn.Name == "EditBtn") EditProductClick(btn, null);
                else if (btn.Name == "DeleteBtn") DeleteProductClick(btn, null);
            }
        }

        private void UpdateStats()
        {
            var products = _viewModel.Products;
            if (products != null)
            {
                TotalProductsCount.Text = products.Count.ToString();
                LowStockCount.Text = products.Count(p => p.IsLowStock && p.Quantity > 0).ToString();
                OutOfStockCount.Text = products.Count(p => p.Quantity <= 0).ToString();
            }
        }

        // ========== EDIT BUTTON ==========
        private void EditProductClick(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var product = btn?.Tag as Product;

            if (product == null) return;

            _editingProductId = product.Id;
            FormTitle.Text = "✏️ EDIT PRODUCT";
            EditNameBox.Text = product.Name;
            EditSkuBox.Text = product.SKU;
            EditPriceBox.Text = product.Price.ToString("0.00");
            EditQuantityBox.Text = product.Quantity.ToString();
            EditThresholdBox.Text = product.LowStockThreshold.ToString();
            EditBarcodeBox.Text = product.Barcode;
            EditImageUrlBox.Text = product.ImageUrl;
        }

        // ========== DELETE BUTTON ==========
        private async void DeleteProductClick(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var product = btn?.Tag as Product;

            if (product == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete {product.Name}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                using (var context = new AppDbContext())
                {
                    var productToDelete = context.Products.Find(product.Id);
                    if (productToDelete != null)
                    {
                        context.Products.Remove(productToDelete);
                        context.SaveChanges();
                    }
                }

                // Remove from the displayed list
                _viewModel.Products.Remove(product);
                UpdateStats();
                ClearForm();

                MessageBox.Show("Product deleted successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting product: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ========== SAVE BUTTON ==========
        private void SaveProduct(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EditNameBox.Text))
            {
                ShowError("Product Name is required");
                return;
            }

            if (string.IsNullOrWhiteSpace(EditSkuBox.Text))
            {
                ShowError("SKU is required");
                return;
            }

            if (!decimal.TryParse(EditPriceBox.Text, out decimal price) || price < 0)
            {
                ShowError("Valid Price is required");
                return;
            }

            if (!int.TryParse(EditQuantityBox.Text, out int quantity) || quantity < 0)
            {
                ShowError("Valid Quantity is required");
                return;
            }

            if (!int.TryParse(EditThresholdBox.Text, out int threshold) || threshold < 0)
            {
                ShowError("Valid Low Stock Threshold is required");
                return;
            }

            var product = new Product
            {
                Id = _editingProductId,
                Name = EditNameBox.Text.Trim(),
                SKU = EditSkuBox.Text.Trim().ToUpper(),
                Price = price,
                Quantity = quantity,
                LowStockThreshold = threshold,
                Barcode = EditBarcodeBox.Text.Trim(),
                ImageUrl = EditImageUrlBox.Text.Trim()
            };

            if (_editingProductId > 0)
            {
                using (var context = new AppDbContext())
                {
                    var existingProduct = context.Products.Find(_editingProductId);
                    if (existingProduct != null)
                    {
                        existingProduct.Name = product.Name;
                        existingProduct.SKU = product.SKU;
                        existingProduct.Price = product.Price;
                        existingProduct.Quantity = product.Quantity;
                        existingProduct.LowStockThreshold = product.LowStockThreshold;
                        existingProduct.Barcode = product.Barcode;
                        existingProduct.ImageUrl = product.ImageUrl;
                        context.SaveChanges();
                    }
                }
                ShowSuccess("Product updated successfully!");
            }
            else
            {
                using (var context = new AppDbContext())
                {
                    if (context.Products.Any(p => p.SKU == product.SKU))
                    {
                        ShowError("SKU already exists!");
                        return;
                    }
                    context.Products.Add(product);
                    context.SaveChanges();
                }
                ShowSuccess("Product added successfully!");
            }

            _viewModel.LoadProducts();
            UpdateStats();
            ClearForm();
        }

        private void CancelEdit(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            _editingProductId = 0;
            FormTitle.Text = "➕ ADD NEW PRODUCT";
            EditNameBox.Text = "";
            EditSkuBox.Text = "";
            EditPriceBox.Text = "";
            EditQuantityBox.Text = "";
            EditThresholdBox.Text = "5";
            EditBarcodeBox.Text = "";
            EditImageUrlBox.Text = "";
            HideMessages();
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
            SuccessText.Visibility = Visibility.Collapsed;

            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += (s, args) => { ErrorText.Visibility = Visibility.Collapsed; timer.Stop(); };
            timer.Start();
        }

        private void ShowSuccess(string message)
        {
            SuccessText.Text = message;
            SuccessText.Visibility = Visibility.Visible;
            ErrorText.Visibility = Visibility.Collapsed;

            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += (s, args) => { SuccessText.Visibility = Visibility.Collapsed; timer.Stop(); };
            timer.Start();
        }

        private void HideMessages()
        {
            ErrorText.Visibility = Visibility.Collapsed;
            SuccessText.Visibility = Visibility.Collapsed;
        }

        private T FindVisualChild<T>(DependencyObject parent, string name) where T : FrameworkElement
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T element && element.Name == name)
                    return element;

                var result = FindVisualChild<T>(child, name);
                if (result != null)
                    return result;
            }
            return null;
        }
    }
}