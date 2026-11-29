using Dapper;
using Lab4_Polyclinic.Entities;
using Lab4_Polyclinic.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Lab4_Polyclinic.Repositories.Implementations;

public class MedicalServiceRepository : IMedicalServiceRepository
{
    private readonly IConnectionString _connectionString;
    private readonly ILogger<MedicalServiceRepository> _logger;

    public MedicalServiceRepository(IConnectionString connectionString, ILogger<MedicalServiceRepository> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    public void Create(MedicalService service)
    {
        _logger.LogInformation("Добавление медицинской услуги");
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"INSERT INTO ""MedicalServices"" (""Name"", ""Type"") VALUES (@Name, @Type)";
            connection.Execute(sql, service);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении услуги");
            throw;
        }
    }

    public void Update(MedicalService service)
    {
        _logger.LogInformation("Обновление медицинской услуги");
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"UPDATE ""MedicalServices"" SET ""Name"" = @Name, ""Type"" = @Type WHERE ""Id"" = @Id";
            connection.Execute(sql, service);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении услуги");
            throw;
        }
    }

    public void Delete(int id)
    {
        _logger.LogInformation("Удаление услуги с ID {Id}", id);
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"DELETE FROM ""MedicalServices"" WHERE ""Id"" = @Id";
            connection.Execute(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении услуги");
            throw;
        }
    }

    public MedicalService ReadById(int id)
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"SELECT * FROM ""MedicalServices"" WHERE ""Id"" = @Id";
            return connection.QuerySingle<MedicalService>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении услуги по ID");
            throw;
        }
    }

    public IEnumerable<MedicalService> ReadAll()
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"SELECT * FROM ""MedicalServices""";
            return connection.Query<MedicalService>(sql);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении списка услуг");
            throw;
        }
    }
}