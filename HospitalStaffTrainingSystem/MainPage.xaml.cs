using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace HospitalStaffTrainingSystem
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {

        string db = "Data Source=R103-PC04;Initial Catalog=albertwatbin_BHKHospital;User ID=sa;Password=sap;Encrypt=False";
        public MainPage()
        {
            this.InitializeComponent();
        }

        public void NavigateByRole(string role)
        {
            switch (role)
            {
                case "Admin":
                    this.Frame.Navigate(typeof(AdministratorPage));
                    break;
                case "Nurse":
                    this.Frame.Navigate(typeof(NursePage));
                    break;
                case "Doctor":
                    this.Frame.Navigate(typeof(DoctorPage));
                    break;
                default:

                    break;
            }

        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {

            var selectedRole = (RoleComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            var email = EmailTextBox.Text;
            var password = PasswordTextBox.Password;

            if (string.IsNullOrEmpty(email))
            {
                String message = "Please enter email.";
                ErrorText.Text = message;
            }
            else if (string.IsNullOrEmpty(password))
            {
                String message = "Password is required.";
                ErrorText.Text = message;
            }
            else if (string.IsNullOrEmpty(selectedRole))
            {
                String message = "Please select a role.";
                ErrorText.Text = message;
            }
            else if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(password))
            {
                String message = "Please enter email and password";
                ErrorText.Text = message;
            }
            else if (string.IsNullOrEmpty(selectedRole) && string.IsNullOrEmpty(password))
            {
                String message = "Please select a role and enter password.";
                ErrorText.Text = message;
            }
            else if (string.IsNullOrEmpty(selectedRole) && string.IsNullOrEmpty(email))
            {
                String message = "Please select a role and enter email.";
                ErrorText.Text = message;
            }
            else if (string.IsNullOrEmpty(selectedRole) && string.IsNullOrEmpty(email) && string.IsNullOrEmpty(password))
            {
                String message = "Please select a role and enter email and password";
                ErrorText.Text = message;
            }


            SqlConnection conn = new SqlConnection(db);

            conn.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;

            cmd.CommandText = "SELECT * FROM login_tbl WHERE email = @email AND password = @pass AND role = @rol";

            SqlParameter useremail = new SqlParameter("@email", System.Data.SqlDbType.VarChar);
            SqlParameter userPassword = new SqlParameter("@pass", System.Data.SqlDbType.VarChar);
            SqlParameter userRole = new SqlParameter("@rol", System.Data.SqlDbType.VarChar);

            useremail.Value = email;
            userPassword.Value = password;
            userRole.Value = selectedRole;

            cmd.Parameters.Add(useremail);
            cmd.Parameters.Add(userPassword);
            cmd.Parameters.Add(userRole);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                NavigateByRole(selectedRole);
            }
            else
            {
                String message = "Invalid Email or Password.";
                ErrorText.Text = message;
            }

            conn.Close();
        }
    }

}
