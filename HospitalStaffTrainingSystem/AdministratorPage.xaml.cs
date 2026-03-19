using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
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
    public sealed partial class AdministratorPage : Page
    {
        public AdministratorPage()
        {
            this.InitializeComponent();
        }

        public async void ShowMessage(string message)
        {
            var dialog = new Windows.UI.Popups.MessageDialog(message);
            await dialog.ShowAsync();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage("This module allow the administrator to register new hospital staff including nurses and doctors.");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            ShowMessage("This Section displays all registered staff and allows management of their records.");
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            ShowMessage("Create new training modules for hospital staff to improve skills and compliance.");
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            ShowMessage("Assign training modules to specific staff members based on roles.");
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            ShowMessage("View Reports on staff performance, training, and system activity.");
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            ShowMessage("You have been logged out.");
        }
    }
}
