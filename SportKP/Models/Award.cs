using System;

namespace SportKP.Models
{
    public class Award : ObservableObject
    {
        private int _awardId;
        private string _athleteName = "";
        private string _competitionName = "";
        private string _awardType = "";
        private string _place = "";
        private DateTime _awardDate;

        public int award_id { get => _awardId; set => SetProperty(ref _awardId, value); }
        public string athlete_name { get => _athleteName; set => SetProperty(ref _athleteName, value); }
        public string competition_name { get => _competitionName; set => SetProperty(ref _competitionName, value); }
        public string award_type { get => _awardType; set => SetProperty(ref _awardType, value); }
        public string place { get => _place; set => SetProperty(ref _place, value); }
        public DateTime award_date { get => _awardDate; set => SetProperty(ref _awardDate, value); }

        public string AwardDateDisplay => award_date.ToString("dd.MM.yyyy");

        public string PlaceDisplay
        {
            get
            {
                return place switch
                {
                    "1 место" => "1 место",
                    "2 место" => "2 место",
                    "3 место" => "3 место",
                    _ => place
                };
            }
        }
    }
}