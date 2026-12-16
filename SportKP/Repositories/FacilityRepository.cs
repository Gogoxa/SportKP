using Dapper;
using Npgsql;
using SportKP.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportKP.Repositories
{
    public class FacilityRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<Facility>> GetAllAsync()
        {
            using var conn = new NpgsqlConnection(_connStr);

            var result = await conn.QueryAsync<Facility>(
                @"SELECT facility_id, name, city, street, building, construction_year,
                         area, ceiling_height, 
                         CAST(NULL AS VARCHAR(50)) AS surface_type, CAST(NULL AS BOOLEAN) AS has_roof, 
                         CAST(NULL AS INTEGER) AS stands_capacity, CAST(NULL AS VARCHAR(50)) AS grass_type, CAST(NULL AS BOOLEAN) AS has_running_tracks
                  FROM sports_hall
          
                  UNION ALL
          
                  SELECT facility_id, name, city, street, building, construction_year,
                         CAST(NULL AS NUMERIC(10, 2)) AS area, CAST(NULL AS NUMERIC(5, 2)) AS ceiling_height,
                         surface_type, has_roof,
                         CAST(NULL AS INTEGER) AS stands_capacity, CAST(NULL AS VARCHAR(50)) AS grass_type, CAST(NULL AS BOOLEAN) AS has_running_tracks
                  FROM courts
          
                  UNION ALL
          
                  SELECT facility_id, name, city, street, building, construction_year,
                         CAST(NULL AS NUMERIC(10, 2)) AS area, CAST(NULL AS NUMERIC(5, 2)) AS ceiling_height,
                         CAST(NULL AS VARCHAR(50)) AS surface_type, CAST(NULL AS BOOLEAN) AS has_roof,
                         stands_capacity, grass_type, has_running_tracks
                  FROM stadiums
          
                  ORDER BY name"); 

            return result.ToList();
        }

        public async Task UpdateAsync(Facility facility)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.OpenAsync(); 

            using var tx = await conn.BeginTransactionAsync();

            try
            {
                await conn.ExecuteAsync(
                    @"UPDATE sports_facilities 
                      SET name = @name, city = @city, street = @street, building = @building, construction_year = @year
                      WHERE facility_id = @id",
                    new
                    {
                        name = facility.name,
                        city = facility.city,
                        street = facility.street,
                        building = facility.building,
                        year = facility.construction_year,
                        id = facility.facility_id
                    },
                    transaction: tx); 

                if (facility.TypeDisplay == "Спортзал")
                {
                    await conn.ExecuteAsync(
                        "UPDATE sports_hall SET area = @area, ceiling_height = @height WHERE facility_id = @id",
                        new { area = facility.area, height = facility.ceiling_height, id = facility.facility_id },
                        transaction: tx);
                }
                else if (facility.TypeDisplay == "Корт")
                {
                    await conn.ExecuteAsync(
                        "UPDATE courts SET surface_type = @surface, has_roof = @roof WHERE facility_id = @id",
                        new { surface = facility.surface_type, roof = facility.has_roof, id = facility.facility_id },
                        transaction: tx);
                }
                else if (facility.TypeDisplay == "Стадион")
                {
                    await conn.ExecuteAsync(
                        "UPDATE stadiums SET stands_capacity = @capacity, grass_type = @grass, has_running_tracks = @tracks WHERE facility_id = @id",
                        new { capacity = facility.stands_capacity, grass = facility.grass_type, tracks = facility.has_running_tracks, id = facility.facility_id },
                        transaction: tx);
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<int> CreateAsync(Facility facility, string facilityType)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.OpenAsync();
            using var tx = await conn.BeginTransactionAsync();

            try
            {
                int newId = await conn.ExecuteScalarAsync<int>(
                    @"INSERT INTO sports_facilities (name, city, street, building, construction_year)
                      VALUES (@name, @city, @street, @building, @year)
                      RETURNING facility_id",
                    new
                    {
                        name = facility.name,
                        city = facility.city,
                        street = facility.street,
                        building = facility.building,
                        year = facility.construction_year
                    },
                    transaction: tx);

                facility.facility_id = newId;

                if (facilityType == "Спортзал")
                {
                    await conn.ExecuteAsync(
                        @"INSERT INTO sports_hall (facility_id, name, city, street, building, construction_year, area, ceiling_height)
                  VALUES (@id, @name, @city, @street, @building, @year, @area, @height)",
                        new
                        {
                            id = newId,
                            name = facility.name,
                            city = facility.city,
                            street = facility.street,
                            building = facility.building,
                            year = facility.construction_year,
                            area = facility.area,
                            height = facility.ceiling_height
                        },
                        transaction: tx);
                }
                else if (facilityType == "Корт")
                {
                    await conn.ExecuteAsync(
                        @"INSERT INTO courts (facility_id, name, city, street, building, construction_year, surface_type, has_roof)
                  VALUES (@id, @name, @city, @street, @building, @year, @surface, @roof)",
                        new
                        {
                            id = newId,
                            name = facility.name,
                            city = facility.city,
                            street = facility.street,
                            building = facility.building,
                            year = facility.construction_year,
                            surface = facility.surface_type,
                            roof = facility.has_roof
                        },
                        transaction: tx);
                }
                else if (facilityType == "Стадион")
                {
                    await conn.ExecuteAsync(
                        @"INSERT INTO stadiums (facility_id, name, city, street, building, construction_year, stands_capacity, grass_type, has_running_tracks)
                  VALUES (@id, @name, @city, @street, @building, @year, @capacity, @grass, @tracks)",
                        new
                        {
                            id = newId,
                            name = facility.name,
                            city = facility.city,
                            street = facility.street,
                            building = facility.building,
                            year = facility.construction_year,
                            capacity = facility.stands_capacity,
                            grass = facility.grass_type,
                            tracks = facility.has_running_tracks
                        },
                        transaction: tx);
                }

                await tx.CommitAsync();
                return newId;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteAsync(int facilityId, string facilityType)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.OpenAsync();
            using var tx = await conn.BeginTransactionAsync();

            try
            {
                if (facilityType == "Спортзал")
                {
                    await conn.ExecuteAsync(
                        "DELETE FROM sports_hall WHERE facility_id = @id",
                        new { id = facilityId }, transaction: tx);
                }
                else if (facilityType == "Корт")
                {
                    await conn.ExecuteAsync(
                        "DELETE FROM courts WHERE facility_id = @id",
                        new { id = facilityId }, transaction: tx);
                }
                else if (facilityType == "Стадион")
                {
                    await conn.ExecuteAsync(
                        "DELETE FROM stadiums WHERE facility_id = @id",
                        new { id = facilityId }, transaction: tx);
                }

                await conn.ExecuteAsync(
                    "DELETE FROM sports_facilities WHERE facility_id = @id",
                    new { id = facilityId }, transaction: tx);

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