using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace MiniHttpServer.ORM
{
    public sealed class OrmContext : IOrmContext
    {
        private readonly string _connectionString;
        public OrmContext(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            _connectionString = connectionString;
        }

        public async Task<IReadOnlyList<T>> GetAllAsync<T>(
            string tableName,
            CancellationToken cancellationToken = default)
            where T : class, new()
        {
            SqlCommand command = SqlScriptBuilder.BuildGetAll(tableName);

            await using SqlConnection connection = new SqlConnection(_connectionString);

            await connection.OpenAsync(cancellationToken);

            command.Connection = connection;

            await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

            List<T> result = await DataMapper.MapAllAsync<T>(reader, cancellationToken);

            return result;
        }

        public async Task<int> InsertAsync<T>(
            string tableName,
            T entity,
            CancellationToken cancellationToken = default)
            where T : class
        {
            SqlCommand command = SqlScriptBuilder.BuildInsert(tableName, entity);

            await using SqlConnection connection = new SqlConnection(_connectionString);

            await connection.OpenAsync(cancellationToken);

            command.Connection = connection;

            int affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);

            return affectedRows;
        }

        public async Task<int> UpdateAsync<T>(
            string tableName,
            int id,
            T entity,
            CancellationToken cancellationToken = default)
            where T : class
        {
            SqlCommand command = SqlScriptBuilder.BuildUpdate(tableName, id, entity);

            await using SqlConnection connection = new SqlConnection(_connectionString);

            await connection.OpenAsync(cancellationToken);

            command.Connection = connection;

            int affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);

            return affectedRows;
        }

        public async Task<int> DeleteAsync(
            string tableName,
            int id,
            CancellationToken cancellationToken = default)
        {
            SqlCommand command = SqlScriptBuilder.BuildDelete(tableName, id);

            await using SqlConnection connection = new SqlConnection(_connectionString);

            await connection.OpenAsync(cancellationToken);

            command.Connection = connection;

            int affectedRows = await command.ExecuteNonQueryAsync(cancellationToken);

            return affectedRows;
        }

        public async Task<T?> GetByIdAsync<T>(
            string tableName,
            int id,
            CancellationToken cancellationToken = default)
            where T : class, new()
        {
            SqlCommand command = SqlScriptBuilder.BuildGetById(tableName, id);

            await using SqlConnection connection = new SqlConnection(_connectionString);

            await connection.OpenAsync(cancellationToken);

            command.Connection = connection;

            await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

            List<T> rows = await DataMapper.MapAllAsync<T>(reader, cancellationToken);

            return rows.Count > 0 ? rows[0] : null;
        }
    }
}
