using POS.Application.Interfaces.Services;
using POS.Core.Entities;
using POS.Presentation.Commands;
using System.Windows.Input;

namespace POS.Presentation.ViewModels
{
    public class SupplierDialogViewModel : ViewModelBase
    {
        private readonly ISupplierService _supplierService;
        private Supplier _supplier;

        public Supplier Supplier
        {
            get => _supplier;
            set { _supplier = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public SupplierDialogViewModel(ISupplierService supplierService, Supplier supplier = null)
        {
            _supplierService = supplierService;
            Supplier = supplier ?? new Supplier();

            SaveCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(Cancel);
        }

        private async void SaveChanges(object parameter)
        {
            if (Supplier.Id == 0)
            {
                await _supplierService.AddSupplierAsync(Supplier);
            }
            else
            {
                _supplierService.UpdateSupplier(Supplier);
            }

            await _supplierService.SaveChangesAsync();
            (parameter as System.Windows.Window)?.Close();
        }

        private void Cancel(object parameter)
        {
            (parameter as System.Windows.Window)?.Close();
        }
    }
}
