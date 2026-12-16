using Dapper;
using Npgsql;
using SportKP.Models;

namespace SportKP.Repositories
{
    public class AuditLogRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<ApplicationLog>> GetApplicationsLogAsync()
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<ApplicationLog>(
                @"SELECT log_id, application_id, action_type, old_status, new_status, changed_at, changed_by
                  FROM project.applications_log 
                  ORDER BY changed_at DESC");
            return result.ToList();
        }

        public async Task<List<TrainingLog>> GetTrainingsLogAsync()
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<TrainingLog>(
                @"SELECT log_id, training_id, action_type, coach_id, training_date, duration_minutes, changed_at, changed_by
                  FROM project.trainings_log 
                  ORDER BY changed_at DESC");
            return result.ToList();
        }

        public async Task<List<CompetitionLog>> GetCompetitionsLogAsync()
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<CompetitionLog>(
                @"SELECT log_id, competition_id, action_type, name, start_date, end_date, changed_at, changed_by
                  FROM project.competitions_log 
                  ORDER BY changed_at DESC");
            return result.ToList();
        }
    }
}