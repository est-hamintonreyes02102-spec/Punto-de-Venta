using POS.Application.Interfaces.Services;
using POS.Core.Entities;
using POS.Presentation.Commands;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace POS.Presentation.ViewModels
{
    public class SaleViewModel : ViewModelBase
    {
        private readonly IProductService _productService;
        private readonly ISaleService _saleService;
        private readonly IAuthService _authService;

        private string _searchQuery;
        private ObservableCollection<Product> _searchResults;
        private ObservableCollection<CartItemViewModel> _cart;
        private decimal _total;

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                _searchQuery = value;
                OnPropertyChanged();
                SearchProductsAsync();
            }
        }

        public ObservableCollection<Product> SearchResults
        {
            get => _searchResults;
            set { _searchResults = value; OnPropertyChanged(); }
        }

        public ObservableCollection<CartItemViewModel> Cart
        {
            get => _cart;
            set { _cart = value; OnPropertyChanged(); }
        }

        public decimal Total
        {
            get => _total;
            set { _total = value; OnPropertyChanged(); }
        }

        public ICommand AddToCartCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand CompleteSaleCommand { get; }

        public SaleViewModel(IProductService productService, ISaleService saleService, IAuthService authService)
        {
            _productService = productService;
            _saleService = saleService;
            _authService = authService;

            Cart = new ObservableCollection<CartItemViewModel>();
            SearchResults = new ObservableCollection<Product>();

            AddToCartCommand = new RelayCommand(AddToCart);
            RemoveFromCartCommand = new RelayCommand(RemoveFromCart);
            CompleteSaleCommand = new RelayCommand(CompleteSale, CanCompleteSale);

            Cart.CollectionChanged += (s, e) => RecalculateTotal();
        }

        private async void SearchProductsAsync()
        {
            if (!string.IsNullOrWhiteSpace(SearchQuery) && SearchQuery.Length > 1)
            {
                var allProducts = await _productService.GetAllProductsAsync();
                var filtered = allProducts.Where(p => p.Name.ToLower().Contains(SearchQuery.ToLower()));
                SearchResults = new ObservableCollection<Product>(filtered);
            }
            else
            {
                SearchResults.Clear();
            }
        }

        private void AddToCart(object product)
        {
            if (product is Product p)
            {
                var existingItem = Cart.FirstOrDefault(item => item.Product.Id == p.Id);
                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    Cart.Add(new CartItemViewModel(p));
                }
                RecalculateTotal();
            }
        }

        private void RemoveFromCart(object cartItem)
        {
            if (cartItem is CartItemViewModel item)
            {
                Cart.Remove(item);
            }
        }

        private async void CompleteSale(object obj)
        {
            await _saleService.CreateSaleAsync(Cart, _authService.CurrentUser.Id, null);
            Cart.Clear();
            // Show success message
        }

        private bool CanCompleteSale(object obj)
        {
            return Cart.Any();
        }

        private void RecalculateTotal()
        {
            Total = Cart.Sum(item => item.Subtotal);
            (CompleteSaleCommand as RelayCommand).RaiseCanExecuteChanged();
        }
    }
}
