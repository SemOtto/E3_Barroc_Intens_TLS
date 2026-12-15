
using BarrocIntensTLS.Data;
using BarrocIntensTLS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace BarrocIntensTLS
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void LoginButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string password = PasswordInput.Password;

            ErrorText.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ShowError("Vul je e-mailadres en wachtwoord in.");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                var employee = await db.Employees
                    .Include(e => e.Department)
                    .FirstOrDefaultAsync(e => e.Email == email);

                if (employee == null ||
                    employee.IsActive != true ||
                    string.IsNullOrWhiteSpace(employee.PasswordHash) ||
                    !BCrypt.Net.BCrypt.Verify(
                        password,
                        employee.PasswordHash))
                {
                    ShowError("Ongeldig e-mailadres of wachtwoord.");
                    return;
                }

                UserSession.CurrentEmployee = employee;

                Frame.Navigate(typeof(MainLayout));
            }
            catch
            {
                ShowError("Er ging iets mis bij het inloggen. Controleer de databaseverbinding.");
            }
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}
