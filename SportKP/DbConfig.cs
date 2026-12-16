using System.Configuration;

namespace SportKP
{
    public static class DbConfig
    {
        private static readonly string BaseConn = ConfigurationManager.ConnectionStrings["BaseConnection"]?.ConnectionString
            ?? throw new Exception("Не найдена строка BaseConnection в App.config");

        private static readonly string AdminConn = ConfigurationManager.ConnectionStrings["AdminConnection"]?.ConnectionString
            ?? throw new Exception("Не найдена строка AdminConnection в App.config");

        private static readonly string AthleteConn = ConfigurationManager.ConnectionStrings["AthleteConnection"]?.ConnectionString
            ?? throw new Exception("Не найдена строка AthleteConnection в App.config");

        private static readonly string CoachConn = ConfigurationManager.ConnectionStrings["CoachConnection"]?.ConnectionString
            ?? throw new Exception("Не найдена строка CoachConnection в App.config");

        private static readonly string OrganizerConn = ConfigurationManager.ConnectionStrings["OrganizerConnection"]?.ConnectionString
            ?? throw new Exception("Не найдена строка OrganizerConnection в App.config");

        public static string ConnectionString { get; private set; } = BaseConn;

        public static void SetRole(string role, int? profileId)
        {
            string baseConn = role switch
            {
                "admin" => AdminConn,
                "coach" => CoachConn,
                "organizer" => OrganizerConn,
                "athlete" => AthleteConn,
                _ => BaseConn
            };

            ConnectionString = profileId.HasValue
                ? $"{baseConn};Options=-c app.current_user_id={profileId.Value}"
                : baseConn;
        }

        public static void ResetToBase()
        {
            ConnectionString = BaseConn;
        }
    }
}