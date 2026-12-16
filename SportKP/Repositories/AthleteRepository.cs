using Dapper;
using Npgsql;
using SportKP.Models;
using System.Windows.Controls;

namespace SportKP.Repositories
{
    public class AthleteRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        private const string SelectSql = @"
            SELECT a.athlete_id, a.club_id, a.last_name, a.first_name, a.middle_name, 
                   a.gender, a.sport_rank, a.career_start_date, a.career_end_date,
                   sc.name AS club_name,
                   CASE WHEN u.user_id IS NOT NULL THEN TRUE ELSE FALSE END AS has_account,
                   fn_get_athlete_experience(a.athlete_id) AS experience_years
            FROM athletes a
            LEFT JOIN sports_clubs sc ON sc.club_id = a.club_id
            LEFT JOIN users u ON u.athlete_id = a.athlete_id";

        public async Task<List<Athlete>> GetAllAsync()
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<Athlete>(
                SelectSql + " ORDER BY a.last_name, a.first_name");
            return result.ToList();
        }

        public async Task<List<Athlete>> GetByCoachAsync(int coachId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<Athlete>(
                SelectSql + @"
                WHERE EXISTS (
                    SELECT 1
                    FROM training_participation tp
                    JOIN trainings t ON t.training_id = tp.training_id
                    WHERE tp.athlete_id = a.athlete_id
                      AND t.coach_id = @coachId
                )
                ORDER BY a.last_name, a.first_name",
                new { coachId });
            return result.ToList();
        }

        public async Task<int> CreateAsync(int clubId, string lastName, string firstName, string? middleName, string gender, string? sportRank, DateTime startDate, DateTime? endDate)
        {
            using var conn = new NpgsqlConnection(_connStr);

            var p = new DynamicParameters();
            p.Add("p_club_id", clubId);
            p.Add("p_last_name", lastName);
            p.Add("p_first_name", firstName);
            p.Add("p_middle_name", middleName);
            p.Add("p_gender", gender);
            p.Add("p_sport_rank", sportRank);
            p.Add("p_career_start_date", startDate, dbType: System.Data.DbType.Date);
            p.Add("p_career_end_date", endDate, dbType: System.Data.DbType.Date);
            p.Add("p_athlete_id", dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.InputOutput);

            await conn.ExecuteAsync(
                @"CALL project.add_athlete(
                    p_club_id := @p_club_id, 
                    p_last_name := @p_last_name, 
                    p_first_name := @p_first_name, 
                    p_middle_name := @p_middle_name, 
                    p_gender := CAST(@p_gender AS project.athlete_gender_enum), 
                    p_sport_rank := @p_sport_rank, 
                    p_career_start_date := @p_career_start_date, 
                    p_career_end_date := @p_career_end_date, 
                    p_athlete_id := @p_athlete_id
                )", p);

            return p.Get<int>("p_athlete_id");
        }

        public async Task UpdateAsync(int athleteId, int clubId, string lastName, string firstName, string? middleName, string gender, string? sportRank, DateTime startDate, DateTime? endDate)
        {
            using var conn = new NpgsqlConnection(_connStr);

            var p = new DynamicParameters();
            p.Add("p_athlete_id", athleteId);
            p.Add("p_club_id", clubId);
            p.Add("p_last_name", lastName);
            p.Add("p_first_name", firstName);
            p.Add("p_middle_name", middleName);
            p.Add("p_gender", gender);
            p.Add("p_sport_rank", sportRank);
            p.Add("p_career_start_date", startDate, dbType: System.Data.DbType.Date);
            p.Add("p_career_end_date", endDate, dbType: System.Data.DbType.Date);

            await conn.ExecuteAsync(
                @"CALL project.update_athlete(
                    p_athlete_id := @p_athlete_id, 
                    p_club_id := @p_club_id, 
                    p_last_name := @p_last_name, 
                    p_first_name := @p_first_name, 
                    p_middle_name := @p_middle_name, 
                    p_gender := CAST(@p_gender AS project.athlete_gender_enum), 
                    p_sport_rank := @p_sport_rank, 
                    p_career_start_date := @p_career_start_date, 
                    p_career_end_date := @p_career_end_date
                )", p);
        }

        public async Task DeleteAsync(int athleteId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "CALL project.delete_athlete(@p_athlete_id)",
                new { p_athlete_id = athleteId });
        }
    }
}