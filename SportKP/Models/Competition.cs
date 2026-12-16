using System;

namespace SportKP.Models
{
    public class Competition : ObservableObject
    {
        private int _competitionId;
        private int _sportId;
        private int _organizerId;
        private int _facilityId;
        private string _name = "";
        private string _sportName = "";
        private string _organizerName = "";
        private string _facilityName = "";
        private DateTime _startDate;
        private DateTime _endDate;
        private string _level = "";
        private string _applicationStatus = "";

        private bool _hasApplication; 

        public int competition_id { get => _competitionId; set => SetProperty(ref _competitionId, value); }
        public int sport_id { get => _sportId; set => SetProperty(ref _sportId, value); }
        public int organizer_id { get => _organizerId; set => SetProperty(ref _organizerId, value); }
        public int facility_id { get => _facilityId; set => SetProperty(ref _facilityId, value); }

        public string name { get => _name; set => SetProperty(ref _name, value); }
        public string sport_name { get => _sportName; set => SetProperty(ref _sportName, value); }
        public string organizer_name { get => _organizerName; set => SetProperty(ref _organizerName, value); }
        public string facility_name { get => _facilityName; set => SetProperty(ref _facilityName, value); }

        public DateTime start_date { get => _startDate; set => SetProperty(ref _startDate, value); }
        public DateTime end_date { get => _endDate; set => SetProperty(ref _endDate, value); }
        public string level { get => _level; set => SetProperty(ref _level, value); }
        public string application_status
        {
            get => _applicationStatus;
            set => SetProperty(ref _applicationStatus, value);
        }

        public bool has_application { get => _hasApplication; set => SetProperty(ref _hasApplication, value); }

        public string DatesDisplay => $"{start_date:dd.MM.yyyy} - {end_date:dd.MM.yyyy}";
        public string StatusDisplay => has_application ? "Заявка подана" : "Можно подать заявку";

        public bool CanEdit => start_date > DateTime.Now;
    }
}