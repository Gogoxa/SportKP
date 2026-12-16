using System;
using System.Collections.Generic;

namespace SportKP.Models
{
    public class Club : ObservableObject
    {
        private int _clubId;
        private string _name = "";
        private DateTime? _foundingDate;
        private int _athletesCount;
        private List<Athlete> _athletes = new();

        public int club_id
        {
            get => _clubId;
            set => SetProperty(ref _clubId, value);
        }

        public string name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public DateTime? founding_date
        {
            get => _foundingDate;
            set
            {
                if (SetProperty(ref _foundingDate, value))
                    OnPropertyChanged(nameof(FoundedDisplay));
            }
        }

        public int AthletesCount
        {
            get => _athletesCount;
            set => SetProperty(ref _athletesCount, value);
        }

        public List<Athlete> Athletes
        {
            get => _athletes;
            set => SetProperty(ref _athletes, value);
        }

        public string FoundedDisplay => founding_date?.ToString("dd.MM.yyyy") ?? "—";
    }
}