using Dapper;
using Npgsql;
using SportKP.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportKP.Repositories
{
    public class InventoryRepository
    {
        private readonly string _connStr = DbConfig.ConnectionString;

        public async Task<List<Inventory>> GetAllAsync()
        {
            using var conn = new NpgsqlConnection(_connStr);
            var result = await conn.QueryAsync<Inventory>(
                @"SELECT i.inventory_id, i.sport_id, i.name, i.material, s.name AS sport_name
                  FROM inventory i
                  JOIN sports s ON s.sport_id = i.sport_id
                  ORDER BY s.name, i.name");
            return result.ToList();
        }

        public async Task<int> CreateAsync(int sportId, string name, string material)
        {
            using var conn = new NpgsqlConnection(_connStr);
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO inventory (sport_id, name, material)
                  VALUES (@sportId, @name, @material)
                  RETURNING inventory_id",
                new { sportId, name, material });
        }

        public async Task UpdateAsync(int inventoryId, int sportId, string name, string material)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                @"UPDATE inventory 
                  SET sport_id = @sportId, name = @name, material = @material
                  WHERE inventory_id = @inventoryId",
                new { inventoryId, sportId, name, material });
        }

        public async Task DeleteAsync(int inventoryId)
        {
            using var conn = new NpgsqlConnection(_connStr);
            await conn.ExecuteAsync(
                "DELETE FROM inventory WHERE inventory_id = @inventoryId",
                new { inventoryId });
        }
    }
}