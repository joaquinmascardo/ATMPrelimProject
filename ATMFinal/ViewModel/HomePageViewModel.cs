using ATMFinal.Model;
using ATMFinal.View;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ATMFinal.ViewModel
{
    public class HomePageViewModel : ObservableObject
    {
        public UserModel CurrentUser { get; }

        public ATMAccount Account { get; set; }

        public ObservableCollection<string> Transactions { get; set; }

        // 🆕 INPUT AMOUNT
        private double _amount;
        public double Amount
        {
            get => _amount;
            set
            {
                _amount = value;
                OnPropertyChanged();
            }
        }

        private string _message;
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged();
            }
        }

        public ICommand DepositCommand { get; }
        public ICommand WithdrawCommand { get; }

        public ICommand OpenAccountsCommand { get; }
        public ICommand OpenTransactionCommand { get; }

        public HomePageViewModel(UserModel currentUser)
        {
            CurrentUser = currentUser;

            Account = new ATMAccount
            {
                AccountName = currentUser.Username,
                Balance = 1000
            };

            Transactions = new ObservableCollection<string>();

            DepositCommand = new RelayCommand(_ => Deposit());
            WithdrawCommand = new RelayCommand(_ => Withdraw());

            OpenAccountsCommand = new RelayCommand(_ => OpenAccounts());
            OpenTransactionCommand = new RelayCommand(_ => OpenTransaction());
        }

        private void Deposit()
        {
            if (Amount > 0)
            {
                Account.Balance += Amount;
                Transactions.Add($"Deposited ₱{Amount}");
                Message = "Deposit successful!";
                Amount = 0;
            }
            else
            {
                Message = "Enter a valid amount.";
            }
        }

        private void Withdraw()
        {
            if (Amount > 0 && Amount <= Account.Balance)
            {
                Account.Balance -= Amount;
                Transactions.Add($"Withdrew ₱{Amount}");
                Message = "Withdrawal successful!";
                Amount = 0;
            }
            else
            {
                Message = "Invalid or insufficient balance.";
            }
        }

        private void OpenAccounts()
        {
            var window = new AccountsPage();
            window.Show();
        }

        private void OpenTransaction()
        {
            var window = new TransactionPage();
            window.Show();
        }
    }
}