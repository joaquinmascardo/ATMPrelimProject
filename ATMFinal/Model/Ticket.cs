using ATMFinal.ViewModel;
using System;

namespace ATMFinal.Model
{
    public class Ticket : ObservableObject
    {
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

        public DateTime DateCreated { get; set; } = DateTime.Now;
    }
}