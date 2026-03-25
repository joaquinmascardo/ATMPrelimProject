using ATMFinal.Model;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ATMFinal.ViewModel
{
    public class TransactionViewModel : ObservableObject
    {
        public ObservableCollection<Ticket> Tickets { get; set; }

        private string _title;
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }

        private string _description;
        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        public ICommand SubmitTicketCommand { get; }

        public TransactionViewModel()
        {
            Tickets = new ObservableCollection<Ticket>();
            SubmitTicketCommand = new RelayCommand(_ => SubmitTicket());
        }

        private void SubmitTicket()
        {
            if (!string.IsNullOrWhiteSpace(Title) &&
                !string.IsNullOrWhiteSpace(Description))
            {
                Tickets.Add(new Ticket
                {
                    Title = Title,
                    Description = Description
                });

                // Clear input
                Title = string.Empty;
                Description = string.Empty;
            }
        }
    }
}