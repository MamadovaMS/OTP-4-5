using Dapper;
using Lab4_Polyclinic.Entities;
using Lab4_Polyclinic.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Lab4_Polyclinic.Repositories.Implementations;

public class DoctorRepository : IDoctorRepository
{
    private readonly IConnectionString _connectionString;
    private readonly ILogger<DoctorRepository> _logger;

    public DoctorRepository(IConnectionString connectionString, ILogger<DoctorRepository> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    public void Create(Doctor doctor)
    {
        _logger.LogInformation("Добавление врача");
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"INSERT INTO ""Doctors"" (""FullName"", ""Specialty"") VALUES (@FullName, @Specialty)";
            connection.Execute(sql, doctor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении врача");
            throw;
        }
    }

    public void Update(Doctor doctor)
    {
        _logger.LogInformation("Обновление врача");
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"UPDATE ""Doctors"" SET ""FullName"" = @FullName, ""Specialty"" = @Specialty WHERE ""Id"" = @Id";
            connection.Execute(sql, doctor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении врача");
            throw;
        }
    }

    public void Delete(int id)
    {
        _logger.LogInformation("Удаление врача с ID {Id}", id);
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"DELETE FROM ""Doctors"" WHERE ""Id"" = @Id";
            connection.Execute(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении врача");
            throw;
        }
    }

    public Doctor ReadById(int id)
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"SELECT * FROM ""Doctors"" WHERE ""Id"" = @Id";
            return connection.QuerySingle<Doctor>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении врача по ID");
            throw;
        }
    }

    public IEnumerable<Doctor> ReadAll()
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"SELECT * FROM ""Doctors""";
            return connection.Query<Doctor>(sql);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении списка врачей");
            throw;
        }
    }
}