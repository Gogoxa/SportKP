using System;

namespace SportKP.Models
{
    public class Sport : ObservableObject
    {
        private int _sportId;
        private string _name = "";
        private string _sportType = "";
        private string _seasonality = "";

        public int sport_id
        {
            get => _sportId;
            set => SetProperty(ref _sportId, value);
        }

        public string name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string sport_type
        {
            get => _sportType;
            set => SetProperty(ref _sportType, value);
        }

        public string seasonality
        {
            get => _seasonality;
            set => SetProperty(ref _seasonality, value);
        }
    }
}