using POS.Core.Entities;

namespace POS.Presentation.ViewModels
{
    public class CartItemViewModel : ViewModelBase
    {
        private int _quantity;
        public Product Product { get; }

        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Subtotal));
            }
        }

        public decimal Subtotal => Product.SalePrice * Quantity;

        public CartItemViewModel(Product product)
        {
            Product = product;
            Quantity = 1;
        }
    }
}
