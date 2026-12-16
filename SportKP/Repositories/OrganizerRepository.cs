using Dapper;
using Npgsql;
using SportKP.Models;

namespace SportKP.Repositories
{
    public class OrganizerRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<Organizer>> GetAllAsync()
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<Organizer>(
                @"SELECT o.organizer_id, o.name, o.email, 
                      CASE WHEN u.user_id IS NOT NULL THEN TRUE ELSE FALSE END AS has_account
                  FROM organizers o 
                  LEFT JOIN users u ON o.organizer_id = u.organizer_id
                  ORDER BY o.name");
            return result.ToList();
        }

        public async Task<int> CreateAsync(string name, string email)
        {
            using var conn = new NpgsqlConnection(_connStr);

            var p = new DynamicParameters();
            p.Add("p_name", name);
            p.Add("p_email", email);
            p.Add("p_organizer_id", dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.InputOutput);

            await conn.ExecuteAsync(
                @"CALL project.add_organizer(
                    p_name := @p_name, 
                    p_email := @p_email, 
                    p_organizer_id := @p_organizer_id
                )", p);

            return p.Get<int>("p_organizer_id");
        }

        public async Task UpdateAsync(int organizerId, string name, string email)
        {
            using var conn = new NpgsqlConnection(_connStr);

            await conn.ExecuteAsync(
                @"CALL project.update_organizer(
                    p_organizer_id := @p_organizer_id, 
                    p_name := @p_name, 
                    p_email := @p_email
                )",
                new
                {
                    p_organizer_id = organizerId,
                    p_name = name,
                    p_email = email
                });
        }

        public async Task DeleteAsync(int organizerId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "CALL project.delete_organizer(@p_organizer_id)",
                new { p_organizer_id = organizerId });
        }
    }
}