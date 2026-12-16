using Dapper;
using Npgsql;
using SportKP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportKP.Repositories
{
    public class UserRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;
        public async Task<User?> GetByLoginAsync(string login)
        {
            using var conn = new NpgsqlConnection(_connStr);
            return await conn.QueryFirstOrDefaultAsync<User>(
                @"SELECT u.user_id, u.login, u.password, u.role,
                           u.athlete_id, u.coach_id, u.organizer_id, u.created_at,
                           COALESCE(
                               a.last_name || ' ' || a.first_name || ' ' || COALESCE(a.middle_name, ''),
                               c.last_name || ' ' || c.first_name || ' ' || COALESCE(c.middle_name, ''),
                               o.name,
                               u.login
                           ) AS display_name
                    FROM users u
                    LEFT JOIN athletes a ON a.athlete_id = u.athlete_id
                    LEFT JOIN coaches c ON c.coach_id = u.coach_id
                    LEFT JOIN organizers o ON o.organizer_id = u.organizer_id
                    WHERE u.login = @login",
                new { login });
        }

        public async Task<bool> LoginExistsAsync(string login)
        {
            using var conn = new NpgsqlConnection(_connStr);
            var count = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM users WHERE login = @login", new { login });
            return count > 0;
        }

        public async Task<int> CreateAsync(NpgsqlConnection conn, NpgsqlTransaction tx, 
                                    string login, string password, string role, int? athleteId, int? coachId, int? organizerId)
        {
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO users (login, password, role, athlete_id, coach_id, organizer_id)
                  VALUES (@login, @password, CAST(@role AS user_role_enum), @athlete, @coach, @organizer)
                  RETURNING user_id",
                new { login, password, role, athlete = athleteId, coach = coachId, organizer = organizerId },
                tx);
        }

        public async Task<int> CreateAthleteAsync(NpgsqlConnection conn, NpgsqlTransaction tx,
            string lastName, string firstName, string? middleName, string gender, int clubId)
        {
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO athletes (last_name, first_name, middle_name, gender, club_id, career_start_date)
                  VALUES (@lastName, @firstName, @middleName, CAST(@gender AS athlete_gender_enum), @clubId, @careerStartDate) 
                  RETURNING athlete_id",
                new { lastName, firstName, middleName, gender, clubId, careerStartDate = DateTime.Today }, 
                tx);
        }

        public async Task<int> CreateCoachAsync(NpgsqlConnection conn, NpgsqlTransaction tx,
            string lastName, string firstName, string? middleName, string category)
        {
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO coaches (last_name, first_name, middle_name, category, employment_start_date)
                  VALUES (@lastName, @firstName, @middleName, CAST(@category AS coach_category_enum), @employmentStartDate) 
                  RETURNING coach_id",
                new { lastName, firstName, middleName, category, employmentStartDate = DateTime.Today },
                tx);
        }

        public async Task<int> CreateOrganizerAsync(NpgsqlConnection conn, NpgsqlTransaction tx,
            string name, string email)
        {
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO organizers (name, email)
                  VALUES (@name, @email) 
                  RETURNING organizer_id",
                new { name, email },
                tx);
        }

        public async Task CreateUserForProfileAsync(string login, string passwordHash, string role, int? athleteId, int? coachId, int? organizerId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                @"INSERT INTO users (login, password, role, athlete_id, coach_id, organizer_id)
                  VALUES (@login, @password, CAST(@role AS user_role_enum), @athlete, @coach, @organizer)",
                new { login, password = passwordHash, role, athlete = athleteId, coach = coachId, organizer = organizerId });
        }
    }
}
