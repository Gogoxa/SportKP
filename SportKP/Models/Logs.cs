using System;

namespace SportKP.Models
{
    public class ApplicationLog
    {
        public int log_id { get; set; }
        public int application_id { get; set; }
        public string action_type { get; set; } = "";
        public string? old_status { get; set; }
        public string? new_status { get; set; }
        public DateTime changed_at { get; set; }
        public string changed_by { get; set; } = "";
    }

    public class TrainingLog
    {
        public int log_id { get; set; }
        public int training_id { get; set; }
        public string action_type { get; set; } = "";
        public int? coach_id { get; set; }
        public DateTime? training_date { get; set; }
        public int? duration_minutes { get; set; }
        public DateTime changed_at { get; set; }
        public string changed_by { get; set; } = "";
    }

    public class CompetitionLog
    {
        public int log_id { get; set; }
        public int competition_id { get; set; }
        public string action_type { get; set; } = "";
        public string? name { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
        public DateTime changed_at { get; set; }
        public string changed_by { get; set; } = "";
    }
}