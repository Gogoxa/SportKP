using Dapper;
using Npgsql;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportKP.Repositories
{
    public class ReportRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<Dictionary<string, object>>> ExecuteReportAsync(
            int reportId, Dictionary<string, object> parameters)
        {
            using var conn = new NpgsqlConnection(_connStr);
            string sql = GetSqlByReport(reportId);
            var param = parameters.Count > 0 ? parameters : null;

            var rows = await conn.QueryAsync(sql, param);

            var result = new List<Dictionary<string, object>>();
            foreach (IDictionary<string, object> row in rows)
            {
                result.Add(new Dictionary<string, object>(row));
            }
            return result;
        }

        private string GetSqlByReport(int reportId)
        {
            return reportId switch
            {
                1 => @"SELECT last_name AS ""Фамилия"", 
                              first_name AS ""Имя"", 
                              sport_rank AS ""Разряд"", 
                              club_name AS ""Клуб""
                       FROM project.view_athletes_info
                       WHERE club_id = @clubId
                       ORDER BY last_name",

                2 => @"SELECT name AS ""Соревнование"", 
                              start_date AS ""Начало"", 
                              end_date AS ""Окончание"", 
                              sport AS ""Вид спорта"", 
                              facility AS ""Сооружение""
                       FROM project.view_competitions_info
                       WHERE start_date >= @startDate AND end_date <= @endDate
                       ORDER BY start_date",

                3 => @"SELECT DISTINCT v.last_name AS ""Фамилия"", 
                                       v.first_name AS ""Имя"", 
                                       v.sport_rank AS ""Разряд""
                       FROM project.view_athletes_info v
                       JOIN project.applications app ON app.athlete_id = v.athlete_id
                       WHERE app.competition_id = @competitionId
                       ORDER BY v.last_name",

                4 => @"SELECT DISTINCT c.last_name AS ""Фамилия"", 
                                       c.first_name AS ""Имя"", 
                                       c.category AS ""Категория""
                       FROM coaches c
                       JOIN trainings t ON t.coach_id = c.coach_id
                       WHERE EXTRACT(MONTH FROM t.training_date) = @month
                           AND EXTRACT(YEAR FROM t.training_date) = @year",

                5 => @"SELECT club_name AS ""Клуб"", 
                                athletes_count AS ""Кол-во спортсменов""
                        FROM project.view_clubs_stats
                        WHERE athletes_count >= @minCount
                        ORDER BY athletes_count DESC",

                6 => @"SELECT last_name AS ""Фамилия"", 
                                first_name AS ""Имя"", 
                                award_type AS ""Награда"", 
                                place AS ""Место""
                        FROM project.view_awards_info
                        WHERE award_type = CAST(@awardType AS project.award_type_enum)",

                7 => @"SELECT name AS ""Соревнование"", 
                              sport AS ""Вид спорта"", 
                              facility AS ""Сооружение"", 
                              organizer AS ""Организатор"", 
                              start_date AS ""Дата начала"", 
                              end_date AS ""Дата окончания""
                       FROM project.view_competitions_info
                       ORDER BY start_date",

                8 => @"SELECT last_name || ' ' || LEFT(first_name, 1) || '.' || LEFT(COALESCE(middle_name, ''), 1) || '.' AS ""ФИО"",
                              AGE(COALESCE(career_end_date, CURRENT_DATE), career_start_date)::text AS ""Стаж""
                       FROM athletes",

                9 => @"WITH RECURSIVE calendar AS (
                           SELECT MAKE_DATE(@year, @month, 1) AS day
                           UNION ALL
                           SELECT (day + INTERVAL '1 day')::date 
                           FROM calendar 
                           WHERE day < (MAKE_DATE(@year, @month, 1) + INTERVAL '1 month' - INTERVAL '1 day')::date
                       )
                       SELECT c.day AS ""Дата"", 
                              t.training_date AS ""Время тренировки"", 
                              s.name AS ""Вид спорта""
                       FROM calendar c
                       LEFT JOIN trainings t ON t.training_date::date = c.day
                       LEFT JOIN sports s ON s.sport_id = t.sport_id
                       WHERE t.training_id IS NOT NULL
                       ORDER BY c.day",

                10 => @"SELECT s.name AS ""Вид спорта"",
                               COALESCE(SUM(CASE WHEN c.level = 'международный' THEN 1 ELSE 0 END), 0) AS ""Международный"",
                               COALESCE(SUM(CASE WHEN c.level = 'всероссийский' THEN 1 ELSE 0 END), 0) AS ""Всероссийский"",
                               COALESCE(SUM(CASE WHEN c.level = 'межрегиональный' THEN 1 ELSE 0 END), 0) AS ""Межрегиональный"",
                               COALESCE(SUM(CASE WHEN c.level = 'региональный' THEN 1 ELSE 0 END), 0) AS ""Региональный"",
                               COALESCE(SUM(CASE WHEN c.level = 'муниципальный' THEN 1 ELSE 0 END), 0) AS ""Муниципальный""
                        FROM sports s
                        LEFT JOIN competitions c ON c.sport_id = s.sport_id
                        GROUP BY s.name
                        ORDER BY s.name",

                11 => @"SELECT v.club_name AS ""Клуб"", 
                               v.last_name AS ""Фамилия"", 
                               COUNT(aw.award_id) AS ""Кол-во наград"",
                               ROW_NUMBER() OVER(PARTITION BY v.club_name ORDER BY COUNT(aw.award_id) DESC) AS ""Место в клубе""
                        FROM project.view_athletes_info v
                        LEFT JOIN project.applications app ON app.athlete_id = v.athlete_id
                        LEFT JOIN project.awards aw ON aw.application_id = app.application_id
                        GROUP BY v.club_name, v.last_name
                        ORDER BY club_name, v.last_name, ""Место в клубе""",

                12 => @"WITH coach_stats AS (
                           SELECT coach_id, COUNT(*) as training_count
                           FROM trainings GROUP BY coach_id
                       )
                       SELECT c.last_name AS ""Фамилия"", 
                              c.first_name AS ""Имя"", 
                              cs.training_count AS ""Кол-во тренировок""
                       FROM coaches c
                       JOIN coach_stats cs ON cs.coach_id = c.coach_id
                       WHERE cs.training_count > @count",

                13 => @"SELECT name AS ""Соревнование"", 
                              start_date AS ""Дата начала"", 
                              end_date AS ""Дата окончания""
                       FROM competitions 
                       WHERE competition_id IN (
                           SELECT competition_id FROM applications 
                           WHERE athlete_id IN (SELECT athlete_id FROM athletes WHERE club_id = @clubId)
                       )",

                14 => @"SELECT last_name AS ""Фамилия"", 
                              first_name AS ""Имя"", 
                              career_start_date AS ""Начало карьеры"",
                              EXTRACT(YEAR FROM AGE(COALESCE(career_end_date, CURRENT_DATE), career_start_date)) AS ""Стаж (лет)""
                       FROM athletes
                       WHERE EXTRACT(YEAR FROM career_start_date) < (SELECT AVG(EXTRACT(YEAR FROM career_start_date)) FROM athletes)",

                _ => "SELECT 'Отчет не найден' AS error"
            };
        }
    }
}
