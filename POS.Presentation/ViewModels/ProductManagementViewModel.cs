using POS.Application.Interfaces.Services;
using POS.Core.Entities;
using POS.Presentation.Commands;
using POS.Presentation.Views;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;

namespace POS.Presentation.ViewModels
{
    public class ProductManagementViewModel : ViewModelBase
    {
        private readonly IProductService _productService;
        private readonly IServiceProvider _serviceProvider;
        private bool _isLoading;
        private ObservableCollection<Product> _products;
        private Product _selectedProduct;

        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Product> Products
        {
            get => _products;
            set { _products = value; OnPropertyChanged(); }
        }

        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
                (DeleteProductCommand as RelayCommand).RaiseCanExecuteChanged();
                (EditProductCommand as RelayCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand AddProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand DeleteProductCommand { get; }

        public ProductManagementViewModel(IProductService productService, IServiceProvider serviceProvider)
        {
            _productService = productService;
            _serviceProvider = serviceProvider;

            AddProductCommand = new RelayCommand(AddProduct);
            EditProductCommand = new RelayCommand(EditProduct, CanEditOrDeleteProduct);
            DeleteProductCommand = new RelayCommand(DeleteProduct, CanEditOrDeleteProduct);

            LoadProductsAsync();
        }

        private async void LoadProductsAsync()
        {
            IsLoading = true;
            var products = await _productService.GetAllProductsAsync();
            Products = new ObservableCollection<Product>(products);
            IsLoading = false;
        }

        private void AddProduct(object obj)
        {
            var dialogViewModel = new ProductDialogViewModel(_productService);
            var dialog = new ProductDialog(dialogViewModel);
            dialog.ShowDialog();
            LoadProductsAsync();
        }

        private void EditProduct(object obj)
        {
            var productToEdit = SelectedProduct;
            var dialogViewModel = new ProductDialogViewModel(_productService, productToEdit);
            var dialog = new ProductDialog(dialogViewModel);
            dialog.ShowDialog();
            LoadProductsAsync();
        }

        private async void DeleteProduct(object obj)
        {
            if (SelectedProduct != null)
            {
                var result = MessageBox.Show($"¿Está seguro de que desea eliminar el producto '{SelectedProduct.Name}'?", "Confirmar Eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    _productService.DeleteProduct(SelectedProduct);
                    if (await _productService.SaveChangesAsync())
                    {
                        Products.Remove(SelectedProduct);
                    }
                }
            }
        }

        private bool CanEditOrDeleteProduct(object obj)
        {
            return SelectedProduct != null;
        }
    }
}
