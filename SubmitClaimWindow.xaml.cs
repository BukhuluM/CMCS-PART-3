using System;
using System.Collections.Generic;
using System.Linq;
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
using CMCS_Prototype.Models;

namespace CMCS_Prototype
{
    /// <summary>
    /// Interaction logic for SubmitClaimWindow.xaml
    /// </summary>
    public partial class SubmitClaimWindow : Window
    {
        private Claim _currentClaim;
        public SubmitClaimWindow()
        {
            InitializeComponent();
            _currentClaim = new Claim();
            DataContext = _currentClaim;

            ClaimDatePicker.SelectedDate = DateTime.Today;
            HoursWorkedTextBox.TextChanged += ValidateInputs;
            HourlyRateTextBox.TextChanged += ValidateInputs;
            ClaimDatePicker.SelectedDateChanged += ValidateDate;

        }

        private void ValidateInputs(object sender, TextChangedEventArgs e)
        {
            // Validate Hours Worked
            if (decimal.TryParse(HoursWorkedTextBox.Text, out decimal hours))
            {
                _currentClaim.HoursWorked = hours;
                HoursWorkedError.Visibility = hours > 0 ? Visibility.Collapsed : Visibility.Visible;
                HoursWorkedError.Text = hours > 0 ? "" : "Hours must be greater than 0";
            }
            else
            {
                HoursWorkedError.Visibility = Visibility.Visible;
                HoursWorkedError.Text = "Please enter a valid number";
            }

            // Validate Hourly Rate
            if (decimal.TryParse(HourlyRateTextBox.Text, out decimal rate))
            {
                _currentClaim.HourlyRate = rate;
                HourlyRateError.Visibility = rate > 0 ? Visibility.Collapsed : Visibility.Visible;
                HourlyRateError.Text = rate > 0 ? "" : "Rate must be greater than 0";
            }
            else
            {
                HourlyRateError.Visibility = Visibility.Visible;
                HourlyRateError.Text = "Please enter a valid number";
            }

            // Auto-calculate total (handled by the model's property changed)
        }

        private void ValidateDate(object sender, SelectionChangedEventArgs e)
        {
            if (ClaimDatePicker.SelectedDate.HasValue)
            {
                var selectedDate = ClaimDatePicker.SelectedDate.Value;
                _currentClaim.ClaimDate = selectedDate;

                if (selectedDate > DateTime.Today)
                {
                    DateError.Visibility = Visibility.Visible;
                    DateError.Text = "Claim date cannot be in the future";
                }
                else
                {
                    DateError.Visibility = Visibility.Collapsed;
                }
            }
        }

        private bool IsFormValid()
        {
            return _currentClaim.HoursWorked > 0 &&
                   _currentClaim.HourlyRate > 0 &&
                   _currentClaim.ClaimDate <= DateTime.Today &&
                   MonthComboBox.SelectedItem != null &&
                   !string.IsNullOrEmpty(YearTextBox.Text);
        }

        private void SubmitClaimButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsFormValid())
            {
                MessageBox.Show("Please fix all validation errors before submitting.",
                    "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            
            _currentClaim.Month = (MonthComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            _currentClaim.Year = int.Parse(YearTextBox.Text);
            _currentClaim.Status = "Pending";
            _currentClaim.LecturerName = "Mr Olive Williams";

            
            MessageBox.Show($"Claim submitted successfully!\n\n" +
                          $"Month: {_currentClaim.Month} {_currentClaim.Year}\n" +
                          $"Hours: {_currentClaim.HoursWorked}\n" +
                          $"Rate: {_currentClaim.HourlyRate:C}\n" +
                          $"Total: {_currentClaim.TotalAmount:C}",
                          "Claim Submitted",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);

            this.DialogResult = true;
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }

}


