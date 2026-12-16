using System;

namespace SportKP.Models
{
    public class Organizer : ObservableObject
    {
        private int _organizerId;
        private string _name = "";
        private string _email = "";
        private bool _hasAccount;

        public int organizer_id { get => _organizerId; set => SetProperty(ref _organizerId, value); }
        public string name { get => _name; set => SetProperty(ref _name, value); }
        public string email { get => _email; set => SetProperty(ref _email, value); }
        public bool has_account
        {
            get => _hasAccount;
            set => SetProperty(ref _hasAccount, value);
        }
    }
}