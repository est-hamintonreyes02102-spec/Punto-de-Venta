using POS.Presentation.ViewModels;
using System.Windows;

namespace POS.Presentation.Views
{
    public partial class SupplierDialog : Window
    {
        public SupplierDialog(SupplierDialogViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
