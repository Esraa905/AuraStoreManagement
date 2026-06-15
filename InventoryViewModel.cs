using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using AuraStoreManagement.Models;

namespace AuraStoreManagement.ViewModels
{
    public class InventoryViewModel : BaseViewModel
    {
        private ObservableCollection<Product> _allProducts;      // تخزين كل المنتجات
        private ObservableCollection<Product> _products;         // المنتجات المعروضة (بعد الفلتر)
        private string _searchTerm;
        private Product _selectedProduct;
        private bool _isEditing;
        private string _errorMessage;
        private string _successMessage;
        private User _currentUser;

        // Form properties
        private int _editId;
        private string _editName;
        private string _editSku;
        private decimal _editPrice;
        private int _editQuantity;
        private int _editLowStockThreshold;
        private string _editBarcode;
        private string _editImageUrl;

        public InventoryViewModel()
        {
            _allProducts = new ObservableCollection<Product>();
            _products = new ObservableCollection<Product>();

            LoadProductsCommand = new RelayCommand(_ => LoadProducts());

            LoadProducts();
        }

        public ICommand LoadProductsCommand { get; }

        public User CurrentUser
        {
            get => _currentUser;
            set => SetProperty(ref _currentUser, value);
        }

        public ObservableCollection<Product> Products
        {
            get => _products;
            set => SetProperty(ref _products, value);
        }

        public string SearchTerm
        {
            get => _searchTerm;
            set
            {
                if (SetProperty(ref _searchTerm, value))
                    FilterProducts();  // فلترة المنتجات عند كل حرف
            }
        }

        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                SetProperty(ref _selectedProduct, value);
                if (value != null && !IsEditing)
                    LoadProductToEdit(value);
            }
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public string SuccessMessage
        {
            get => _successMessage;
            set => SetProperty(ref _successMessage, value);
        }

        public int EditId
        {
            get => _editId;
            set => SetProperty(ref _editId, value);
        }

        public string EditName
        {
            get => _editName;
            set => SetProperty(ref _editName, value);
        }

        public string EditSku
        {
            get => _editSku;
            set => SetProperty(ref _editSku, value);
        }

        public decimal EditPrice
        {
            get => _editPrice;
            set => SetProperty(ref _editPrice, value);
        }

        public int EditQuantity
        {
            get => _editQuantity;
            set => SetProperty(ref _editQuantity, value);
        }

        public int EditLowStockThreshold
        {
            get => _editLowStockThreshold;
            set => SetProperty(ref _editLowStockThreshold, value);
        }

        public string EditBarcode
        {
            get => _editBarcode;
            set => SetProperty(ref _editBarcode, value);
        }

        public string EditImageUrl
        {
            get => _editImageUrl;
            set => SetProperty(ref _editImageUrl, value);
        }

        // تحميل كل المنتجات من قاعدة البيانات
        public void LoadProducts()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var productsList = context.Products.OrderBy(p => p.Name).ToList();
                    _allProducts = new ObservableCollection<Product>(productsList);
                    Products = new ObservableCollection<Product>(productsList);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading products: {ex.Message}", "Error");
            }
        }

        // دالة الفلترة الذكية (مثل PosViewModel)
        private void FilterProducts()
        {
            if (string.IsNullOrWhiteSpace(SearchTerm))
            {
                // إذا كان مربع البحث فاضي، اعرض كل المنتجات
                Products = new ObservableCollection<Product>(_allProducts);
                return;
            }

            string searchText = SearchTerm.Trim().ToLower();

            // المنتجات التي تبدأ بالنص المطلوب (أولوية أعلى)
            var startsWithResults = _allProducts.Where(p =>
                p.Name.ToLower().StartsWith(searchText) ||
                p.SKU.ToLower().StartsWith(searchText) ||
                (!string.IsNullOrEmpty(p.Barcode) && p.Barcode.ToLower().StartsWith(searchText))
            );

            // المنتجات التي تحتوي على النص المطلوب
            var containsResults = _allProducts.Where(p =>
                p.Name.ToLower().Contains(searchText) ||
                p.SKU.ToLower().Contains(searchText) ||
                (!string.IsNullOrEmpty(p.Barcode) && p.Barcode.ToLower().Contains(searchText))
            );

            // دمج النتائج مع إعطاء أولوية للـ StartsWith
            var filtered = startsWithResults
                .Union(containsResults)
                .OrderBy(p => p.Name)
                .ToList();

            Products = new ObservableCollection<Product>(filtered);
        }

        private void LoadProductToEdit(Product product)
        {
            if (product == null) return;

            EditId = product.Id;
            EditName = product.Name;
            EditSku = product.SKU;
            EditPrice = product.Price;
            EditQuantity = product.Quantity;
            EditLowStockThreshold = product.LowStockThreshold;
            EditBarcode = product.Barcode;
            EditImageUrl = product.ImageUrl;
            IsEditing = true;
            ErrorMessage = "";
            SuccessMessage = "";
        }
    }
}