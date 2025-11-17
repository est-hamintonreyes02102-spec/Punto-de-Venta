using POS.Presentation.ViewModels;
using System.Windows;

namespace POS.Presentation.Views
{
    public partial class CustomerDialog : Window
    {
        public CustomerDialog(CustomerDialogViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
