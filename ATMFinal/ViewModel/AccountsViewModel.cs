using ATMFinal.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ATMFinal.ViewModel
{
    public class AccountsViewModel : ObservableObject
    {
        public ObservableCollection<ATMAccount> Accounts { get; set; }

        private ATMAccount _selectedAccount;
        public ATMAccount SelectedAccount
        {
            get => _selectedAccount;
            set
            {
                _selectedAccount = value;
                OnPropertyChanged();
            }
        }

        private string _newAccountName;
        public string NewAccountName
        {
            get => _newAccountName;
            set
            {
                _newAccountName = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddAccountCommand { get; }
        public ICommand DeleteAccountCommand { get; }

        public AccountsViewModel()
        {
            Accounts = new ObservableCollection<ATMAccount>();

            AddAccountCommand = new RelayCommand(_ => AddAccount());
            DeleteAccountCommand = new RelayCommand(_ => DeleteAccount());
        }

        private void AddAccount()
        {
            if (!string.IsNullOrWhiteSpace(NewAccountName))
            {
                Accounts.Add(new ATMAccount
                {
                    AccountName = NewAccountName,
                    Balance = 0
                });

                NewAccountName = string.Empty;
            }
        }

        private void DeleteAccount()
        {
            if (SelectedAccount != null)
            {
                Accounts.Remove(SelectedAccount);
            }
        }
    }
}