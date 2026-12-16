using Dapper;
using Npgsql;
using SportKP.Models;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Threading.Tasks;

namespace SportKP.Repositories
{
    public class SportRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<Sport>> GetAllAsync()
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<Sport>(
                @"SELECT sport_id, name, sport_type, seasonality
                  FROM sports
                  ORDER BY name");
            return result.ToList();
        }

        public async Task<int> CreateAsync(string name, string sportType, string seasonality)
        {
            using var conn = new NpgsqlConnection(_connStr);
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO sports (name, sport_type, seasonality)
                  VALUES (@name, CAST(@sportType AS sport_type_enum), CAST(@seasonality AS seasonality_enum))
                  RETURNING sport_id",
                new { name, sportType, seasonality });
        }

        public async Task UpdateAsync(int sportId, string name, string sportType, string seasonality)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                @"UPDATE sports 
                  SET name = @name, 
                      sport_type = CAST(@sportType AS sport_type_enum), 
                      seasonality = CAST(@seasonality AS seasonality_enum)
                  WHERE sport_id = @sportId",
                new { sportId, name, sportType, seasonality });
        }

        public async Task DeleteAsync(int sportId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "DELETE FROM sports WHERE sport_id = @sportId",
                new { sportId }
                );
        }
    }
}