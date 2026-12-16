using Dapper;
using Npgsql;
using SportKP.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportKP.Repositories
{
    public class AwardRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<Award>> GetAwardsAsync(User user)
        {
            using var conn = new NpgsqlConnection(_connStr);

            string sql = @"
                SELECT aw.award_id, aw.award_type, aw.place, aw.award_date,
                       ath.last_name || ' ' || ath.first_name AS athlete_name,
                       c.name AS competition_name
                FROM awards aw
                JOIN applications a ON a.application_id = aw.application_id
                JOIN athletes ath ON ath.athlete_id = a.athlete_id
                JOIN competitions c ON c.competition_id = a.competition_id
                WHERE 1=1";

            if (user.role == "athlete")
            {
                sql += " AND a.athlete_id = @athleteId";
            }
            else if (user.role == "organizer" && user.organizer_id.HasValue)
            {
                sql += " AND c.organizer_id = @organizerId";
            }

            sql += " ORDER BY aw.award_date DESC";

            var result = await conn.QueryAsync<Award>(sql, new
            {
                athleteId = user.athlete_id,
                organizerId = user.organizer_id
            });

            return result.ToList();
        }

        public async Task CreateAwardAsync(int applicationId, string awardType, string place, DateTime date)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                @"INSERT INTO awards (application_id, award_type, place, award_date)
                  VALUES (@applicationId, CAST(@awardType AS award_type_enum), CAST(@place AS place_enum), @date)",
                new { applicationId, awardType, place, date });
        }

        public async Task<bool> HasAwardsForCompetitionAsync(int competitionId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            var count = await conn.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*) 
                  FROM awards aw
                  JOIN applications a ON a.application_id = aw.application_id
                  WHERE a.competition_id = @competitionId",
                new { competitionId });

            return count > 0;
        }
    }
}