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
    /// Interaction logic for PCs_and_Managers.xaml
    /// </summary>
    public partial class PCs_and_Managers : Window
    {
        private List<PendingClaim> _allClaims;

        public PCs_and_Managers()
        {
            InitializeComponent();

            Resources.Add("StatusToColorConverter", new StatusToColorConverter());
            Resources.Add("BoolToVisibilityConverter", new BoolToVisibilityConverter());
            Resources.Add("CanApproveConverter", new CanApproveCoverter());

            Loaded += PCs_and_Managers_Loaded;
        }

        private void PCs_and_Managers_Loaded(object sender, RoutedEventArgs e)
        {
            loadPendingClaims();
            RunAutomatedVerificationChecks();
            UpdateNotificationCount();

        }

        private void loadPendingClaims()
        {
            // Code to load pending claims goes here
            try
            {
                List<PendingClaim> claims = new List<PendingClaim>
                {
                    new PendingClaim { Id = 1001, LecturerName = "Dr. Smith", Month = "January", Hours = 45, Date = "2025-01-15", HourlyRate = 350, TotalAmount = 15750, Status = "Pending" },
                    new PendingClaim { Id = 1002, LecturerName = "Prof. Johnson", Month = "October", Hours = 38, Date = "2025-10-10", HourlyRate = 400, TotalAmount = 15200, Status = "Pending" },
                    new PendingClaim { Id = 1003, LecturerName = "Dr. Van Wyk", Month = "March", Hours = 42, Date = "2025-03-12", HourlyRate = 380, TotalAmount = 15960, Status = "Undeer Review"},
                    new PendingClaim { Id = 1004, LecturerName = "Ms. Qwaqwa", Month = "November", Hours = 40, Date = "2025-11-05", HourlyRate = 320, TotalAmount = 16000, Status = "Pending"},
                    new PendingClaim { Id = 1005, LecturerName = "Mr. James", Month = "July", Hours = 36, Date = "2025-07-20", HourlyRate = 420, TotalAmount = 15120, Status = "Approved" }
                };
                PendingClaimsDataGrid.ItemsSource = claims;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading pending claims: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void RunAutomatedVerificationChecks()
        {
            foreach (var claim in _allClaims)
            { 
                claim.IsFlagged = false;
                claim.FlagReason = "";

                //This will check hourly rates that are higher than contracted range and will flag them
                if (claim.HourlyRate < 300 || claim.HourlyRate > 500)
                {
                    claim.IsFlagged = true;
                    claim.FlagReason += "Hourly rate outside of contract range.";
                }

                if(claim.TotalAmount > 176)
                {
                    claim.IsFlagged = true;
                    claim.FlagReason += $"Hours claimed ({claim.Hours})";
                }

                //Total hours checked against maximum allowed hours per month
                if (claim.Hours > 44 * 4)
                {
                     claim.IsFlagged = true;
                    claim.FlagReason += " Exceeds maximum monthly hours.";
                }
            }

            PendingClaimsDataGrid.Items.Refresh();

        }

        private void UpdateNotificationCount()
        {
            int flaggedCount = _allClaims.Count(c => c.IsFlagged);
            int pendingCount = _allClaims.Count(c => c.Status == "Pending");

            NotificationText.Text = $"{pendingCount} pending claims, {flaggedCount} require attentiom";
        }

        private void ApproveButton_Click(object sender, RoutedEventArgs e)
        {
            // Code to approve selected claim goes here
            if (sender is Button button && button.DataContext is PendingClaim claim )
            {
                MessageBox.Show($"Claim ID {claim.Id} from {claim.LecturerName} has been approved.", 
                    "Approval Successful",
                    MessageBoxButton.OK, 
                    MessageBoxImage.Information);
               
            }
            else
            {
                MessageBox.Show("Please select a claim to approve.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            // Code to reject selected claim goes here
            if (sender is Button button && button.DataContext is PendingClaim claim)
            {
                MessageBox.Show($"Claim ID {claim.Id} from {claim.LecturerName} has been rejected.",
                    "Rejection Successful",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Please select a claim to reject.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ViewDetailsButton_ClickObject(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is PendingClaim claim)
            {
                {
                    string flagInfo = claim.IsFlagged ? $"\n\nFlagged Reason: {claim.FlagReason}" : "";

                    MessageBox.Show($"Claim Details:\n\n" +
                        $"ID: {claim.Id}\n" +
                        $"Lecturer Name: {claim.LecturerName}\n" +
                        $"Month: {claim.Month}\n" +
                        $"Hours: {claim.Hours}\n" +
                        $"Date Submitted: {claim.Date}{flagInfo}",
                        $"Hourly Rate: {claim.HourlyRate}\n" +
                        $"Total Amount: {claim.TotalAmount}\n" +
                        $"Status: {claim.Status}\n" +
                        "Claim Details",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
        }

        private void GenerateReportButton_Click(object sender, RoutedEventArgs e)
        {
            var approvedClaims = _allClaims.Where(c => c.Status == "Approved").ToList();

            if (!approvedClaims.Any())
            {
                MessageBox.Show("No approved claims available to generate report.", "Report Generation", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string reportContent = "MONTHLY CLAIMS REPORT\n===================\n\n";
            decimal totalAmount = 0;

            foreach (var claim in approvedClaims)
            {
                reportContent += $"Claim ID: {claim.Id}\n";
                reportContent += $"Lecturer: {claim.LecturerName}\n";
                reportContent += $"Month: {claim.Month}\n";
                reportContent += $"Hours: {claim.Hours}\n";
                reportContent += $"Amount: {claim.TotalAmount:C}\n";
                reportContent += "-------------------\n";
                totalAmount += claim.TotalAmount;
            }

            reportContent += $"TOTAL AMOUNT FOR APPROVED CLAIMS: {totalAmount:C}\n";
            reportContent += $"NUMBER OF CLAIMS: {approvedClaims.Count}\n";
            
            MessageBox.Show(reportContent, "Monthly Claims Report", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            loadPendingClaims();
            RunAutomatedVerificationChecks();
            UpdateNotificationCount();
        }


        private class PendingClaim
        {
            public int Id { get; set; }
            public string LecturerName { get; set; }
            public string Month { get; set; }
            public int Hours { get; set; }
            public string Date { get; set; }
            public int HourlyRate { get; set; }
            public int TotalAmount { get; set; }
            public string Status { get; set; }
            public bool IsFlagged { get; set; }
            public string FlagReason { get; set; }



        }
    }
}
