using System.Data.SqlClient;
using System.Reflection;
//using Dapper;

namespace FarmRegistryApp.Services;

public class DapperRepo
{
    //private readonly string _connectionString;

    //public DapperRepo(string connectionString)
    //{
    //    _connectionString = connectionString;
    //}

    //private SqlConnection GetConnection() => new SqlConnection(_connectionString);

    //public async Task<IEnumerable<T>> GetAllAsync<T>(string tableName)
    //{
    //    using var conn = GetConnection();
    //    return await conn.QueryAsync<T>($"SELECT * FROM {tableName}");
    //}

    //public async Task<T?> GetByIdAsync<T>(string tableName, int id)
    //{
    //    using var conn = GetConnection();
    //    return await conn.QueryFirstOrDefaultAsync<T>($"SELECT * FROM {tableName} WHERE Id = @Id", new { Id = id });
    //}

    //public async Task<int> InsertAsync<T>(string tableName, T entity)
    //{
    //    var props = typeof(T).GetProperties().Where(p => p.Name != "Id");
    //    var columns = string.Join(",", props.Select(p => p.Name));
    //    var parameters = string.Join(",", props.Select(p => "@" + p.Name));

    //    var sql = $"INSERT INTO {tableName} ({columns}) VALUES ({parameters})";

    //    using var conn = GetConnection();
    //    return await conn.ExecuteAsync(sql, entity);
    //}

    //public async Task<int> UpdateAsync<T>(string tableName, T entity)
    //{
    //    var props = typeof(T).GetProperties().Where(p => p.Name != "Id");
    //    var setClause = string.Join(",", props.Select(p => $"{p.Name} = @{p.Name}"));

    //    var sql = $"UPDATE {tableName} SET {setClause} WHERE Id = @Id";

    //    using var conn = GetConnection();
    //    return await conn.ExecuteAsync(sql, entity);
    //}

    //public async Task<int> DeleteAsync(string tableName, int id)
    //{
    //    using var conn = GetConnection();
    //    return await conn.ExecuteAsync($"DELETE FROM {tableName} WHERE Id = @Id", new { Id = id });
    //}
}

