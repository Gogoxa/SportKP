using Dapper;
using Npgsql;
using SportKP.Models;
using System.Threading.Tasks;

namespace SportKP.Repositories
{
    public class DashboardRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<DashboardStats> GetStatsAsync()
        {
            using var conn = new NpgsqlConnection(_connStr);

            var result = await conn.QueryFirstOrDefaultAsync<DashboardStats>(
                "SELECT * FROM project.fn_get_dashboard_stats()");

            return result ?? new DashboardStats();
        }
    }
}