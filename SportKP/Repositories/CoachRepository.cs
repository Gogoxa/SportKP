using Dapper;
using Npgsql;
using SportKP.Models;

namespace SportKP.Repositories
{
    public class CoachRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<Coach>> GetAllAsync()
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<Coach>(
                @"SELECT c.coach_id, c.last_name, c.first_name, c.middle_name, 
                         c.category, c.employment_start_date,
                         CASE WHEN u.user_id IS NOT NULL THEN TRUE ELSE FALSE END AS has_account
                  FROM coaches c
                  LEFT JOIN users u ON c.coach_id = u.coach_id
                  ORDER BY c.last_name, c.first_name");
            return result.ToList();
        }

        public async Task<int> CreateAsync(string lastName, string firstName, string? middleName, string category, DateTime startDate)
        {
            using var conn = new NpgsqlConnection(_connStr);

            var p = new DynamicParameters();
            p.Add("p_last_name", lastName);
            p.Add("p_first_name", firstName);
            p.Add("p_middle_name", middleName);
            p.Add("p_category", category);
            p.Add("p_employment_start_date", startDate, dbType: System.Data.DbType.Date);
            p.Add("p_coach_id", dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.InputOutput);

            await conn.ExecuteAsync(
                @"CALL project.add_coach(
                    p_last_name := @p_last_name, 
                    p_first_name := @p_first_name, 
                    p_middle_name := @p_middle_name, 
                    p_category := CAST(@p_category AS project.coach_category_enum), 
                    p_employment_start_date := @p_employment_start_date, 
                    p_coach_id := @p_coach_id
                )", p);

            return p.Get<int>("p_coach_id");
        }

        public async Task UpdateAsync(int coachId, string lastName, string firstName, string? middleName, string category, DateTime startDate)
        {
            using var conn = new NpgsqlConnection(_connStr);

            await conn.ExecuteAsync(
                @"CALL project.update_coach(
                    p_coach_id := @p_coach_id, 
                    p_last_name := @p_last_name, 
                    p_first_name := @p_first_name, 
                    p_middle_name := @p_middle_name, 
                    p_category := CAST(@p_category AS project.coach_category_enum), 
                    p_employment_start_date := @p_employment_start_date
                )",
                new
                {
                    p_coach_id = coachId,
                    p_last_name = lastName,
                    p_first_name = firstName,
                    p_middle_name = middleName,
                    p_category = category,
                    p_employment_start_date = startDate
                });
        }

        public async Task DeleteAsync(int coachId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "CALL project.delete_coach(@p_coach_id)",
                new { p_coach_id = coachId });
        }
    }
}