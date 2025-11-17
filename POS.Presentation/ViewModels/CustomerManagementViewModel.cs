using POS.Application.Interfaces.Services;
using POS.Core.Entities;
using POS.Presentation.Commands;
using POS.Presentation.Views;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace POS.Presentation.ViewModels
{
    public class CustomerManagementViewModel : ViewModelBase
    {
        private readonly ICustomerService _customerService;
        private ObservableCollection<Customer> _customers;
        private Customer _selectedCustomer;

        public ObservableCollection<Customer> Customers
        {
            get => _customers;
            set { _customers = value; OnPropertyChanged(); }
        }

        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                _selectedCustomer = value;
                OnPropertyChanged();
                (DeleteCustomerCommand as RelayCommand).RaiseCanExecuteChanged();
                (EditCustomerCommand as RelayCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand AddCustomerCommand { get; }
        public ICommand EditCustomerCommand { get; }
        public ICommand DeleteCustomerCommand { get; }

        public CustomerManagementViewModel(ICustomerService customerService)
        {
            _customerService = customerService;

            AddCustomerCommand = new RelayCommand(AddCustomer);
            EditCustomerCommand = new RelayCommand(EditCustomer, CanEditOrDelete);
            DeleteCustomerCommand = new RelayCommand(DeleteCustomer, CanEditOrDelete);

            LoadCustomersAsync();
        }

        private async void LoadCustomersAsync()
        {
            var customers = await _customerService.GetAllCustomersAsync();
            Customers = new ObservableCollection<Customer>(customers);
        }

        private void AddCustomer(object obj)
        {
            var dialogViewModel = new CustomerDialogViewModel(_customerService);
            var dialog = new CustomerDialog(dialogViewModel);
            dialog.ShowDialog();
            LoadCustomersAsync();
        }

        private void EditCustomer(object obj)
        {
            var customerToEdit = SelectedCustomer;
            var dialogViewModel = new CustomerDialogViewModel(_customerService, customerToEdit);
            var dialog = new CustomerDialog(dialogViewModel);
            dialog.ShowDialog();
            LoadCustomersAsync();
        }

        private async void DeleteCustomer(object obj)
        {
            if (SelectedCustomer != null)
            {
                var result = MessageBox.Show($"¿Seguro que quieres eliminar a {SelectedCustomer.Name}?", "Confirmar", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    _customerService.DeleteCustomer(SelectedCustomer);
                    await _customerService.SaveChangesAsync();
                    Customers.Remove(SelectedCustomer);
                }
            }
        }

        private bool CanEditOrDelete(object obj)
        {
            return SelectedCustomer != null;
        }
    }
}
