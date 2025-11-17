using POS.Application.Interfaces.Services;
using POS.Core.Entities;
using POS.Presentation.Commands;
using System.Windows.Input;

namespace POS.Presentation.ViewModels
{
    public class ProductDialogViewModel : ViewModelBase
    {
        private readonly IProductService _productService;
        private Product _product;

        public Product Product
        {
            get => _product;
            set
            {
                _product = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ProductDialogViewModel(IProductService productService, Product product = null)
        {
            _productService = productService;
            Product = product ?? new Product();

            SaveCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(Cancel);
        }

        private async void SaveChanges(object parameter)
        {
            if (Product.Id == 0) // New Product
            {
                await _productService.AddProductAsync(Product);
            }
            else // Existing Product
            {
                _productService.UpdateProduct(Product);
            }

            await _productService.SaveChangesAsync();
            (parameter as System.Windows.Window)?.Close();
        }

        private void Cancel(object parameter)
        {
            (parameter as System.Windows.Window)?.Close();
        }
    }
}
