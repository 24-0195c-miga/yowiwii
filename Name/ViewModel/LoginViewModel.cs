using Name.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows;

namespace Name.ViewModel
{
    internal class LoginViewModel : ObservableObject
    {

        public UserModel CurrentUser { get; set; }

        private void ExecuteLogin(object? parameter)
        {
            var password = parameter as PasswordBox;
            if (password != null)
            {
                CurrentUser.Password = password.Password;
            }
            if (CurrentUser.Username.Trim() == "admin" && CurrentUser.Password.Trim() == "1234")
            {

                var newViewModel = new HomePageViewModel(CurrentUser);
                var loginWindow = new View.HomePage();
                loginWindow.DataContext = newViewModel;
                loginWindow.Show();
                //close the current main window
                Application.Current.MainWindow.Close();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
