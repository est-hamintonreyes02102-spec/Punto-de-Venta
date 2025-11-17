using POS.Application.Interfaces.Services;
using System.Windows;

namespace POS.Presentation.Views
{
    public partial class LoginWindow : Window
    {
        private readonly IAuthService _authService;

        public LoginWindow(IAuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameTextBox.Text;
            var password = PasswordBox.Password;

            var user = await _authService.LoginAsync(username, password);

            if (user != null)
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Credenciales inválidas. Por favor, inténtelo de nuevo.", "Error de Inicio de Sesión", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
