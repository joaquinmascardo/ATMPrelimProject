using ATMFinal.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using ATMFinal.Model;
using System.Windows.Controls;

namespace ATMFinal.ViewModel
{
    public class LoginViewModel : ObservableObject
    {
        public UserModel CurrentUser { get; set; }

        public ICommand LoginCommand { get; set; }
       

        public LoginViewModel()
        {
            CurrentUser = new UserModel();
            LoginCommand = new RelayCommand(ExecuteLogin);
        }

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
                CurrentUser.StatusMessage = "Invalid Username or Password.";
            }
        }

    }
}