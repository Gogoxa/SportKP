using Dapper;
using Npgsql;
using SportKP.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportKP.Repositories
{
    public class ApplicationRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<ApplicationC>> GetApplicationsAsync(User user)
        {
            using var conn = new NpgsqlConnection(_connStr);

            string sql = @"SELECT application_id, submission_date, status, athlete_name, competition_name, organizer_name
                FROM project.view_applications_info
                WHERE 1=1"; 

            if (user.role == "athlete")
            {
                sql += " AND athlete_id = @athleteId";
            }
            else if (user.role == "organizer" && user.organizer_id.HasValue)
            {
                sql += " AND organizer_id = @organizerId";
            }

            sql += " ORDER BY submission_date DESC";

            var result = await conn.QueryAsync<ApplicationC>(sql, new
            {
                athleteId = user.athlete_id,
                organizerId = user.organizer_id
            });

            return result.ToList();
        }

        public async Task<List<ApplicationC>> GetApplicationsForCompetitionAsync(int competitionId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            return (await conn.QueryAsync<ApplicationC>(
               @"SELECT a.application_id, a.submission_date, a.status,
                         ath.athlete_id, ath.last_name || ' ' || ath.first_name AS athlete_name,
                         c.name AS competition_name
                  FROM applications a
                  JOIN athletes ath ON ath.athlete_id = a.athlete_id
                  JOIN competitions c ON c.competition_id = a.competition_id
                  WHERE a.competition_id = @competitionId
                  ORDER BY ath.last_name",
                new { competitionId })).ToList();
        }

        public async Task UpdateStatusAsync(int applicationId, string status)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "UPDATE applications SET status = CAST(@status AS application_status_enum) WHERE application_id = @applicationId",
                new { applicationId, status });
        }

        public async Task DeleteAsync(int applicationId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "DELETE FROM applications WHERE application_id = @applicationId",
                new { applicationId });
        }
    }
}