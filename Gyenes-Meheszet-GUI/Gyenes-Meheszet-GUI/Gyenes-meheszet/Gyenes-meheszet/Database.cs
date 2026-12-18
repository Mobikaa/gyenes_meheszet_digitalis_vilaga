using System.Data;
using Npgsql;
using System.Threading.Tasks;

namespace Gyenes_meheszet
{
    public static class Database
    {
        public static string ConnectionString { get; set; } = "Host=localhost;Port=5432;Username=postgres;Password=asd;Database=gyenes_meheszet;";

        public static NpgsqlConnection GetOpenConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static async Task<NpgsqlConnection> GetOpenConnectionAsync()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            await conn.OpenAsync();
            return conn;
        }

        public static async Task<DataTable> GetDataTableAsync(string sql, params NpgsqlParameter[]? parameters)
        {
            var dt = new DataTable();
            await using var conn = await GetOpenConnectionAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            await using var reader = await cmd.ExecuteReaderAsync();
            dt.Load(reader);
            return dt;
        }

        public static async Task<int> ExecuteNonQueryAsync(string sql, params NpgsqlParameter[]? parameters)
        {
            await using var conn = await GetOpenConnectionAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            return await cmd.ExecuteNonQueryAsync();
        }
    }
}
