using System;

namespace SportKP.Models
{
    public class Athlete : ObservableObject
    {
        private int _athleteId;
        private int _clubId;
        private string _lastName = "";
        private string _firstName = "";
        private string? _middleName;
        private string _gender = "";
        private string? _sportRank;
        private DateTime _careerStartDate;
        private DateTime? _careerEndDate;
        private string? _clubName;
        private bool _hasAccount;
        private int _experienceYears;


        public int athlete_id { get => _athleteId; set => SetProperty(ref _athleteId, value); }
        public int club_id { get => _clubId; set => SetProperty(ref _clubId, value); }
        public string last_name { get => _lastName; set => SetProperty(ref _lastName, value); }
        public string first_name { get => _firstName; set => SetProperty(ref _firstName, value); }
        public string? middle_name { get => _middleName; set => SetProperty(ref _middleName, value); }
        public string gender { get => _gender; set => SetProperty(ref _gender, value); }
        public string? sport_rank { get => _sportRank; set => SetProperty(ref _sportRank, value); }
        public DateTime career_start_date { get => _careerStartDate; set => SetProperty(ref _careerStartDate, value); }
        public DateTime? career_end_date { get => _careerEndDate; set => SetProperty(ref _careerEndDate, value); }
        public string? club_name { get => _clubName; set => SetProperty(ref _clubName, value); }
        public bool has_account
        {
            get => _hasAccount;
            set => SetProperty(ref _hasAccount, value);
        }

        public string FullName => $"{last_name} {first_name} {middle_name}".Trim();

        public int ExperienceYears
        {
            get => _experienceYears;
            set => SetProperty(ref _experienceYears, value);
        }

        public string CareerStatus => career_end_date is null ? "Активен" : "Завершил";

        public string CareerDatesDisplay => $"{career_start_date:dd.MM.yyyy} — " +
            (career_end_date.HasValue ? career_end_date.Value.ToString("dd.MM.yyyy") : "наст. время");

        private Club? _selectedClub;
        public Club? SelectedClub
        {
            get => _selectedClub;
            set
            {
                if (SetProperty(ref _selectedClub, value) && value != null)
                {
                    club_id = value.club_id;
                    club_name = value.name;
                }
            }
        }
    }
}