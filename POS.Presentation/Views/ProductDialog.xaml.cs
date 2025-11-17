using POS.Presentation.ViewModels;
using System.Windows;

namespace POS.Presentation.Views
{
    public partial class ProductDialog : Window
    {
        public ProductDialog(ProductDialogViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
