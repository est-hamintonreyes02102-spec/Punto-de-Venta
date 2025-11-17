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
    public class SupplierManagementViewModel : ViewModelBase
    {
        private readonly ISupplierService _supplierService;
        private ObservableCollection<Supplier> _suppliers;
        private Supplier _selectedSupplier;

        public ObservableCollection<Supplier> Suppliers
        {
            get => _suppliers;
            set { _suppliers = value; OnPropertyChanged(); }
        }

        public Supplier SelectedSupplier
        {
            get => _selectedSupplier;
            set
            {
                _selectedSupplier = value;
                OnPropertyChanged();
                (DeleteSupplierCommand as RelayCommand).RaiseCanExecuteChanged();
                (EditSupplierCommand as RelayCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand AddSupplierCommand { get; }
        public ICommand EditSupplierCommand { get; }
        public ICommand DeleteSupplierCommand { get; }

        public SupplierManagementViewModel(ISupplierService supplierService)
        {
            _supplierService = supplierService;

            AddSupplierCommand = new RelayCommand(AddSupplier);
            EditSupplierCommand = new RelayCommand(EditSupplier, CanEditOrDelete);
            DeleteSupplierCommand = new RelayCommand(DeleteSupplier, CanEditOrDelete);

            LoadSuppliersAsync();
        }

        private async void LoadSuppliersAsync()
        {
            var suppliers = await _supplierService.GetAllSuppliersAsync();
            Suppliers = new ObservableCollection<Supplier>(suppliers);
        }

        private void AddSupplier(object obj)
        {
            var dialogViewModel = new SupplierDialogViewModel(_supplierService);
            var dialog = new SupplierDialog(dialogViewModel);
            dialog.ShowDialog();
            LoadSuppliersAsync();
        }

        private void EditSupplier(object obj)
        {
            var supplierToEdit = SelectedSupplier;
            var dialogViewModel = new SupplierDialogViewModel(_supplierService, supplierToEdit);
            var dialog = new SupplierDialog(dialogViewModel);
            dialog.ShowDialog();
            LoadSuppliersAsync();
        }

        private async void DeleteSupplier(object obj)
        {
            if (SelectedSupplier != null)
            {
                var result = MessageBox.Show($"¿Seguro que quieres eliminar a {SelectedSupplier.Name}?", "Confirmar", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    _supplierService.DeleteSupplier(SelectedSupplier);
                    await _supplierService.SaveChangesAsync();
                    Suppliers.Remove(SelectedSupplier);
                }
            }
        }

        private bool CanEditOrDelete(object obj)
        {
            return SelectedSupplier != null;
        }
    }
}
