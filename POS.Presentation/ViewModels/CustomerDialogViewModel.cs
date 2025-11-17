using POS.Application.Interfaces.Services;
using POS.Core.Entities;
using POS.Presentation.Commands;
using System.Windows.Input;

namespace POS.Presentation.ViewModels
{
    public class CustomerDialogViewModel : ViewModelBase
    {
        private readonly ICustomerService _customerService;
        private Customer _customer;

        public Customer Customer
        {
            get => _customer;
            set { _customer = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public CustomerDialogViewModel(ICustomerService customerService, Customer customer = null)
        {
            _customerService = customerService;
            Customer = customer ?? new Customer();

            SaveCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(Cancel);
        }

        private async void SaveChanges(object parameter)
        {
            if (Customer.Id == 0)
            {
                await _customerService.AddCustomerAsync(Customer);
            }
            else
            {
                _customerService.UpdateCustomer(Customer);
            }

            await _customerService.SaveChangesAsync();
            (parameter as System.Windows.Window)?.Close();
        }

        private void Cancel(object parameter)
        {
            (parameter as System.Windows.Window)?.Close();
        }
    }
}
