using Dapper;
using Lab4_Polyclinic.Entities;
using Lab4_Polyclinic.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Lab4_Polyclinic.Repositories.Implementations;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly IConnectionString _connectionString;
    private readonly ILogger<AppointmentRepository> _logger;

    public AppointmentRepository(IConnectionString connectionString, ILogger<AppointmentRepository> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    // 1. Создание приема (это правило из интерфейса)
    public void Create(Appointment appointment)
    {
        _logger.LogInformation("Создание приема");
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"INSERT INTO ""Appointments"" (""PatientId"", ""DoctorId"", ""AppointmentDate"") 
                        VALUES (@PatientId, @DoctorId, @AppointmentDate)";
            connection.Execute(sql, appointment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании приема");
            throw;
        }
    }

    // 2. Получение списка приемов (тоже правило из интерфейса)
    // Тут есть необязательные параметры (patientId и doctorId), чтобы можно было фильтровать.
    public IEnumerable<Appointment> Read(int? patientId = null, int? doctorId = null)
    {
        _logger.LogInformation("Получение списка приемов");
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            
            // Начинаем запрос. 1=1 нужно, чтобы удобно добавлять условия через AND
            var sql = @"SELECT * FROM ""Appointments"" WHERE 1=1";
            
            // Если передан ID пациента - добавляем фильтр
            if (patientId.HasValue)
                sql += @" AND ""PatientId"" = @patientId";
            
            // Если передан ID врача - добавляем фильтр
            if (doctorId.HasValue)
                sql += @" AND ""DoctorId"" = @doctorId";
            
            // Dapper сам подставит параметры, если они не null
            return connection.Query<Appointment>(sql, new { patientId, doctorId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении списка приемов");
            throw;
        }
    }
}