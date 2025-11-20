using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CMCS_Prototype
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoginButton.Click += LoginButton_Click;

            EmailTextBox.KeyDown += TextBox_KeyDown;
            PasswordBox.KeyDown += TextBox_KeyDown;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            AttemptLogin();
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                AttemptLogin();
            }
        }

        private void AttemptLogin()
        {
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (IsValidLogin(email, password))
            {
                ShowSuccessMessage(email);
                NavigateToDashboard(email);
            }
            else
            {
                MessageBox.Show("Invalid email or password. Please try again.", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                PasswordBox.Clear();
                PasswordBox.Focus();
            }
        }

        private bool IsValidLogin(string email, string password)
        {
            if (!email.Contains("@") || !email.Contains("."))
            {
                return false;
            }


            //  This method is for Lecturer login
            if ((email.ToLower() == "olive.williams@varsitycollege.com" && password == "ki$_4585") ||
                (email.ToLower() == "lecturer@varsitycollege.com" && password == "kiW7896"))
            {
                return true;
            }

            //  This method is for Manager login
            if ((email.ToLower() == "manager@varsitycollge.com" && password == "manager@123") ||
                (email.ToLower() == "admin@varsitycollege.com" && password == "admin@202368"))
            {
                return true;

            }
            return false;
        }

        private void ShowSuccessMessage(string email)
        {
            string role = DetermineUserRole(email);
            MessageBox.Show($"Login successful! Welcome, {email}.", "Login Successful", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private string DetermineUserRole(string email)
        {
            if (email.ToLower().Contains("manager") || email.ToLower().Contains("admin"))
            {
                return "Manager";
            }
            else
            {
                return "Lecturer";
            }
        }

        private void NavigateToDashboard(string email)
        {
            string role = DetermineUserRole(email);
            try
            {
                if (role == "Manager")
                {
                    PCs_and_Managers managerDashboard = new PCs_and_Managers();
                    managerDashboard.Show();

                }
                else
                {
                    LecturerDashboardWindow lecturerDashboard = new LecturerDashboardWindow();
                    lecturerDashboard.Show();
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while navigating to the dashboard: {ex.Message}", "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
