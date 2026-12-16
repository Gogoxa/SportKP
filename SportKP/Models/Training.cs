using System;

namespace SportKP.Models
{
    public class Training : ObservableObject
    {
        private int _trainingId;
        private int _sportId;       
        private int _coachId;       
        private string _sportName = "";
        private string _coachName = "";
        private DateTime _trainingDate;
        private int _durationMinutes;
        private bool _isParticipating;

        public int training_id { get => _trainingId; set => SetProperty(ref _trainingId, value); }
        public int sport_id { get => _sportId; set => SetProperty(ref _sportId, value); } 
        public int coach_id { get => _coachId; set => SetProperty(ref _coachId, value); }
        public string sport_name { get => _sportName; set => SetProperty(ref _sportName, value); }
        public string coach_name { get => _coachName; set => SetProperty(ref _coachName, value); }
        public DateTime training_date { get => _trainingDate; set => SetProperty(ref _trainingDate, value); }
        public int duration_minutes { get => _durationMinutes; set => SetProperty(ref _durationMinutes, value); }
        public bool is_participating { get => _isParticipating; set => SetProperty(ref _isParticipating, value); }

        public string DateDisplay => training_date.ToString("dd.MM.yyyy HH:mm");
        public string StatusDisplay => is_participating ? "Вы записаны" : "Не записан";
        public string ActionButtonText => is_participating ? "Отменить запись" : "Записаться";
        public bool CanEdit => training_date > DateTime.Now;
    }
}