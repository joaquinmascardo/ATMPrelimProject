using ATMFinal.ViewModel;
using System.Windows;

namespace ATMFinal.View
{
    public partial class AccountsPage : Window
    {
        public AccountsPage()
        {
            InitializeComponent();
            DataContext = new AccountsViewModel();
        }
    }
}