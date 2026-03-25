using System.Windows;
using ATMFinal.ViewModel;

namespace ATMFinal.View
{
    public partial class TransactionPage : Window
    {
        public TransactionPage()
        {
            InitializeComponent();
            DataContext = new TransactionViewModel();
        }
    }
}