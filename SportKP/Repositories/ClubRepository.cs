using Dapper;
using Npgsql;
using SportKP.Models;

namespace SportKP.Repositories
{
    public class ClubRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<Club>> GetAllAsync()
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<Club>(
                @"SELECT c.club_id, c.name, c.founding_date, COUNT(a.athlete_id) AS AthletesCount
                  FROM sports_clubs c 
                  LEFT JOIN athletes a ON a.club_id = c.club_id
                  GROUP BY c.club_id, c.name, c.founding_date
                  ORDER BY c.name");
            return result.ToList();
        }

        public async Task<Club?> GetByIdAsync(int clubId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            return await conn.QueryFirstOrDefaultAsync<Club>(
                @"SELECT club_id, name, founding_date
                  FROM sports_clubs
                  WHERE club_id = @clubId",
                new { clubId });
        }

        public async Task<List<Athlete>> GetClubAthletesAsync(int clubId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<Athlete>(
                @"SELECT athlete_id, last_name, first_name, middle_name, 
                         gender, sport_rank, career_start_date, career_end_date
                  FROM athletes
                  WHERE club_id = @clubId
                  ORDER BY last_name, first_name",
                new { clubId });
            return result.ToList();
        }

        public async Task<int> CreateAsync(string name, DateTime? foundingDate)
        {
            using var conn = new NpgsqlConnection(_connStr);
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO sports_clubs (name, founding_date)
                  VALUES (@name, @foundingDate)
                  RETURNING club_id",
                new { name, foundingDate });
        }

        public async Task UpdateAsync(int clubId, string name, DateTime? foundingDate)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                @"UPDATE sports_clubs 
                  SET name = @name, founding_date = @foundingDate
                  WHERE club_id = @clubId",
                new { clubId, name, foundingDate });
        }

        public async Task DeleteAsync(int clubId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "DELETE FROM sports_clubs WHERE club_id = @clubId",
                new { clubId });
        }
    }
}
