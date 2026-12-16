using Dapper;
using Npgsql;
using SportKP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportKP.Repositories
{
    public class TrainingRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<Training>> GetScheduleAsync(User user)
        {
            using var conn = new NpgsqlConnection(_connStr);

            string sql = @"
                SELECT t.training_id, t.training_date, t.duration_minutes,
                       t.sport_id, t.coach_id, 
                       s.name AS sport_name,
                       c.last_name || ' ' || c.first_name AS coach_name,
                       CASE WHEN tp.athlete_id IS NOT NULL THEN TRUE ELSE FALSE END AS is_participating
                FROM trainings t
                JOIN sports s ON s.sport_id = t.sport_id
                JOIN coaches c ON c.coach_id = t.coach_id
                LEFT JOIN training_participation tp 
                       ON tp.training_id = t.training_id AND tp.athlete_id = @athleteId
                WHERE t.training_date >= CURRENT_DATE"; 

            if (user.role == "coach" && user.coach_id.HasValue)
            {
                sql += " AND t.coach_id = @coachId";
            }

            sql += " ORDER BY t.training_date";

            var result = await conn.QueryAsync<Training>(sql, new
            {
                athleteId = user.athlete_id,
                coachId = user.coach_id
            });

            return result.ToList();
        }

        public async Task<List<Training>> GetHistoryAsync(int athleteId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<Training>(
                @"SELECT t.training_id, t.training_date, t.duration_minutes,
                         s.name AS sport_name,
                         c.last_name || ' ' || c.first_name AS coach_name
                  FROM trainings t
                  JOIN sports s ON s.sport_id = t.sport_id
                  JOIN coaches c ON c.coach_id = t.coach_id
                  JOIN training_participation tp ON tp.training_id = t.training_id
                  WHERE t.training_date < CURRENT_DATE
                    AND tp.athlete_id = @athleteId
                  ORDER BY t.training_date DESC",
                new { athleteId });
            return result.ToList();
        }

        public async Task<List<Athlete>> GetParticipantsAsync(int trainingId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<Athlete>(
                @"SELECT a.athlete_id, a.last_name, a.first_name, a.middle_name, a.sport_rank
                  FROM training_participation tp
                  JOIN athletes a ON a.athlete_id = tp.athlete_id
                  WHERE tp.training_id = @trainingId
                  ORDER BY a.last_name, a.first_name",
                new { trainingId });
            return result.ToList();
        }

        public async Task ToggleParticipationAsync(int trainingId, int athleteId, bool isParticipating)
        {
            using var conn = new NpgsqlConnection(_connStr);

            if (isParticipating)
            {
                await conn.ExecuteAsync(
                    "DELETE FROM training_participation WHERE training_id = @trainingId AND athlete_id = @athleteId",
                    new { trainingId, athleteId });
            }
            else
            {
                await conn.ExecuteAsync(
                    "INSERT INTO training_participation (training_id, athlete_id) VALUES (@trainingId, @athleteId) ON CONFLICT DO NOTHING",
                    new { trainingId, athleteId });
            }
        }

        public async Task UpdateAsync(int trainingId, int coachId, int sportId, DateTime date, int duration)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                @"UPDATE trainings 
                  SET coach_id = @coachId, sport_id = @sportId, training_date = @date, duration_minutes = @duration
                  WHERE training_id = @trainingId",
                new { trainingId, coachId, sportId, date, duration });
        }

        public async Task<int> CreateAsync(int coachId, int sportId, DateTime date, int duration)
        {
            using var conn = new NpgsqlConnection(_connStr);
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO trainings (coach_id, sport_id, training_date, duration_minutes)
                  VALUES (@coachId, @sportId, @date, @duration)
                  RETURNING training_id",
                new { coachId, sportId, date, duration });
        }

        public async Task DeleteAsync(int trainingId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "DELETE FROM trainings WHERE training_id = @trainingId",
                new { trainingId });
        }

        public async Task<bool> IsAthleteFreeAsync(int athleteId, DateTime dateTime)
        {
            using var conn = new NpgsqlConnection(_connStr);
            return await conn.ExecuteScalarAsync<bool>(
                "SELECT fn_is_athlete_free_on_date(@athleteId, @dateTime)",
                new { athleteId, dateTime });
        }
        public async Task SaveParticipantsAsync(int trainingId, List<int> athletesIds)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.OpenAsync();
            using var tx = await conn.BeginTransactionAsync();

            try
            {
                await conn.ExecuteAsync(
                    "DELETE FROM training_participation WHERE training_id = @trainingid",
                    new { trainingId }, tx);

                foreach(var athleteId in athletesIds)
                {
                    await conn.ExecuteAsync(
                        "INSERT INTO training_participation (training_id, athlete_id) VALUES (@trainingId, @athleteId)",
                        new { trainingId, athleteId }, tx);
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
    }
}