using System;

namespace SportKP.Models
{
    public class Coach : ObservableObject
    {
        private int _coachId;
        private string _lastName = "";
        private string _firstName = "";
        private string? _middleName;
        private string _category = "";
        private DateTime _employmentStartDate;
        private bool _hasAccount;
        public int coach_id { get => _coachId; set => SetProperty(ref _coachId, value); }
        public string last_name { get => _lastName; set => SetProperty(ref _lastName, value); }
        public string first_name { get => _firstName; set => SetProperty(ref _firstName, value); }
        public string? middle_name { get => _middleName; set => SetProperty(ref _middleName, value); }
        public string category { get => _category; set => SetProperty(ref _category, value); }
        public DateTime employment_start_date { get => _employmentStartDate; set => SetProperty(ref _employmentStartDate, value); }

        public string full_name => $"{last_name} {first_name} {middle_name}".Trim();

        public int ExperienceYears
        {
            get
            {
                var end = DateTime.Today;
                return end.Year - employment_start_date.Year - (end.DayOfYear < employment_start_date.DayOfYear ? 1 : 0);
            }
        }
        public bool has_account
        {
            get => _hasAccount;
            set => SetProperty(ref _hasAccount, value);
        }

        public string EmploymentDateDisplay => employment_start_date.ToString("dd.MM.yyyy");
    }
}