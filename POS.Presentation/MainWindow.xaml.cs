using POS.Presentation.ViewModels;
using System.Windows;

namespace POS.Presentation
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
