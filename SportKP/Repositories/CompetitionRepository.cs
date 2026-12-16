using Dapper;
using Npgsql;
using SportKP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportKP.Repositories
{
    public class CompetitionRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<Competition>> GetAllAsync(int? athleteId)
        {
            using var conn = new NpgsqlConnection(_connStr);

            var result = await conn.QueryAsync<Competition>(
                @"SELECT v.competition_id, v.name, v.start_date, v.end_date, v.level,
                         v.sport_id, v.organizer_id, v.facility_id,
                         v.sport_name, v.facility_name, v.organizer_name,
                         COALESCE((SELECT status::text 
                                   FROM project.view_applications_info 
                                   WHERE competition_id = v.competition_id 
                                     AND athlete_id = @athleteId 
                                   LIMIT 1), '') AS application_status,
                         (v.applications_count > 0 AND EXISTS(
                             SELECT 1 FROM project.view_applications_info 
                             WHERE competition_id = v.competition_id AND athlete_id = @athleteId
                         )) AS has_application
                  FROM project.view_competitions_with_apps v
                  ORDER BY v.start_date",
                new { athleteId });

            return result.ToList();
        }

        public async Task ApplyAsync(int competitionId, int athleteId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "CALL project.submit_application(@p_athlete_id, @p_competition_id)",
                new { p_athlete_id = athleteId, p_competition_id = competitionId });
        }

        public async Task RemoveApplicationAsync(int competitionId, int athleteId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "DELETE FROM applications WHERE competition_id = @competitionId AND athlete_id = @athleteId",
                new { competitionId, athleteId });
        }

        public async Task UpdateAsync(int competitionId, int sportId, int organizerId, int facilityId,
                                     string name, DateTime startDate, DateTime endDate, string level)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                @"UPDATE competitions 
                  SET sport_id = @sportId, organizer_id = @organizerId, facility_id = @facilityId,
                      name = @name, start_date = @startDate, end_date = @endDate, 
                      level = CAST(@level AS competition_level_enum)
                  WHERE competition_id = @competitionId",
                new { competitionId, sportId, organizerId, facilityId, name, startDate, endDate, level });
        }

        public async Task<int> CreateAsync(int sportId, int organizerId, int facilityId,
                             string name, DateTime startDate, DateTime endDate, string level)
        {
            using var conn = new NpgsqlConnection(_connStr);
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO competitions (sport_id, organizer_id, facility_id, name, start_date, end_date, level)
                  VALUES (@sportId, @organizerId, @facilityId, @name, @startDate, @endDate, CAST(@level AS competition_level_enum))
                  RETURNING competition_id",
                new {sportId, organizerId, facilityId, name, startDate, endDate, level });
        }

        public async Task DeleteAsync(int competitionId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "DELETE FROM competitions WHERE competition_id = @competitionId",
                new { competitionId });
        }
    }
}