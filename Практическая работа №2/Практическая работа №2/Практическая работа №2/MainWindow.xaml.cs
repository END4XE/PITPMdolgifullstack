using System.Windows;

namespace DebugPracticeWpf
{
    public partial class MainWindow : Window
    {
        private int _attemptCount = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text;
            string password = PasswordInputBox.Password;
            _attemptCount++;

            string message = BuildAuthMessage(login, password, _attemptCount);

            MessageBox.Show(message, "Результат входа", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private string BuildAuthMessage(string login, string password, int attempt)
        {
            string userDisplay = string.IsNullOrWhiteSpace(login) ? "(пусто)" : login;
            string passDisplay = string.IsNullOrWhiteSpace(password) ? "(пусто)" : password;

            return $"Попытка входа №{attempt}\nЛогин: {userDisplay}\nПароль: {passDisplay}";
        }
    }
}
