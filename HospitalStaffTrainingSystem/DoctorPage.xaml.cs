using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace HospitalStaffTrainingSystem
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class DoctorPage : Page
    {
        public DoctorPage()
        {
            this.InitializeComponent();
        }

        public async void ShowMessage(string message)
        {
            var dialog = new Windows.UI.Popups.MessageDialog(message);
            await dialog.ShowAsync();
        }

        private void SubmitDiagnosisButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(DiagnosisTextBox.Text) && !string.IsNullOrEmpty(PatientNameTextBox.Text))
            {
                ShowMessage("Diagnosis submitted.");
                SuccessBlock.Text = "Diagnosis submitted successfully.";
            }
            else
            {
                ShowMessage("Please enter a diagnosis before submitting.");
                SuccessBlock.Text = "";
                return;
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage("Logged out");
        }
    }
}
