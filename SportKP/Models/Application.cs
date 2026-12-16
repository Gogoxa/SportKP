using System;

namespace SportKP.Models
{
    public class ApplicationC : ObservableObject
    {
        private int _applicationId;
        private string _athleteName = "";
        private string _competitionName = "";
        private string _organizerName = ""; 
        private DateTime _submissionDate;
        private string _status = "Рассматривается";

        public int application_id { get => _applicationId; set => SetProperty(ref _applicationId, value); }
        public string athlete_name { get => _athleteName; set => SetProperty(ref _athleteName, value); }
        public string competition_name { get => _competitionName; set => SetProperty(ref _competitionName, value); }
        public string organizer_name { get => _organizerName; set => SetProperty(ref _organizerName, value); } 

        public DateTime submission_date { get => _submissionDate; set => SetProperty(ref _submissionDate, value); }

        public string status
        {
            get => _status;
            set
            {
                if (SetProperty(ref _status, value))
                {
                    OnPropertyChanged(nameof(StatusDisplay)); 
                }
            }
        }

        public string SubmissionDisplay => submission_date.ToString("dd.MM.yyyy");
        public string StatusDisplay => status;
    }
}