using POS.Presentation.Commands;
using System;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;

namespace POS.Presentation.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private ViewModelBase _currentViewModel;

        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnPropertyChanged();
            }
        }

        public ICommand NavigateToInventoryCommand { get; }
        public ICommand NavigateToSalesCommand { get; }
        public ICommand NavigateToCustomersCommand { get; }
        public ICommand NavigateToSuppliersCommand { get; }
        public ICommand NavigateToReportsCommand { get; }

        public MainViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;

            // Define commands for navigation
            NavigateToInventoryCommand = new RelayCommand(p => ChangeViewModel(_serviceProvider.GetRequiredService<ProductManagementViewModel>()));
            NavigateToSalesCommand = new RelayCommand(p => ChangeViewModel(_serviceProvider.GetRequiredService<SaleViewModel>()));
            NavigateToCustomersCommand = new RelayCommand(p => ChangeViewModel(_serviceProvider.GetRequiredService<CustomerManagementViewModel>()));
            NavigateToSuppliersCommand = new RelayCommand(p => ChangeViewModel(_serviceProvider.GetRequiredService<SupplierManagementViewModel>()));
            NavigateToReportsCommand = new RelayCommand(p => ChangeViewModel(_serviceProvider.GetRequiredService<ReportViewModel>()));

            // Set the initial view to Sales
            CurrentViewModel = _serviceProvider.GetRequiredService<SaleViewModel>();
        }

        private void ChangeViewModel(ViewModelBase viewModel)
        {
            CurrentViewModel = viewModel;
        }
    }
}
