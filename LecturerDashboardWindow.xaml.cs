using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CMCS_Prototype
{
    /// <summary>
    /// Interaction logic for LecturerDashboardWindow.xaml
    /// </summary>
    public partial class LecturerDashboardWindow : Window
    {
        public LecturerDashboardWindow()
        {
            InitializeComponent();
            Loaded += LecturerDashboardWindow_Loaded;

            SubmitNewClaimButton.Click += SubmitNewClaimButton_Click;
        }
        private void LecturerDashboardWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPreviousClaims();
        }

        private void LoadPreviousClaims()
        {
            try
            {
                List<Claim> claims = new List<Claim>
                {
                    new Claim { ClaimID = 1001, Month = "January", Year = 2025, Status = "Approved"},
                    new Claim { ClaimID = 1002, Month = "October", Year = 2025, Status = "Rejected"},
                    new Claim { ClaimID = 1003, Month = "March", Year = 2025, Status = "Approved"},
                    new Claim { ClaimID = 1004, Month = "November", Year = 2025, Status = "Pending"},
                    new Claim { ClaimID = 1005, Month = "July", Year = 2025, Status = "Pending"},

                };
                PreviousClaimsDataGrid.ItemsSource = claims;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading claims: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //This method will open a new submission claim for the user when they want to create aa new one
        private void SubmitNewClaimButton_Click(object sender, RoutedEventArgs e)
        {
            SubmitClaimWindow submitClaimWindow = new SubmitClaimWindow();
            bool? result = submitClaimWindow.ShowDialog();

            if (result == true)
            {
                MessageBox.Show("Submit New Claim form....", "Neew Claim",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadPreviousClaims();
            }
        }

        private void ViewDetailsButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Claim claim)
            {
                MessageBox.Show($"Claim Details:\n\n" +
                    $"Claim ID: {claim.ClaimID}\n" +
                    $"Month: {claim.Month}\n" +
                    $"Year: {claim.Year}\n" +
                    $"Status: {claim.Status}",
                    "Claim Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Logging out...", "Logout",
                MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private class Claim
        {
            public int ClaimID { get; set; }
            public string Month { get; set; }
            public int Year { get; set; }
            public string Status { get; set; }
        }
    }

}


