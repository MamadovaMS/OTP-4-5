using Dapper;
using Lab4_Polyclinic.Entities;
using Lab4_Polyclinic.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Lab4_Polyclinic.Repositories.Implementations;

public class TreatmentPlanRepository : ITreatmentPlanRepository
{
    private readonly IConnectionString _connectionString;
    private readonly ILogger<TreatmentPlanRepository> _logger;

    public TreatmentPlanRepository(IConnectionString connectionString, ILogger<TreatmentPlanRepository> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    public void Create(TreatmentPlan plan)
    {
        _logger.LogInformation("Создание нового плана лечения");
        
        using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
        connection.Open(); 
            
        // НАЧАЛО ТРАНЗАКЦИИ (Требование лабы 5)
        using var transaction = connection.BeginTransaction(); 

        try
        {
            // 1. Вставляем план и сразу получаем его новый Id
            var sqlPlan = @"INSERT INTO ""TreatmentPlans"" (""PatientId"", ""DoctorId"", ""DateCreated"") 
                            VALUES (@PatientId, @DoctorId, @DateCreated) RETURNING ""Id""";
            
            var planId = connection.QuerySingle<int>(sqlPlan, plan, transaction);

            // 2. Вставляем услуги для этого плана
            var sqlService = @"INSERT INTO ""PlanServices"" (""PlanId"", ""ServiceId"", ""Quantity"") 
                               VALUES (@PlanId, @ServiceId, @Quantity)";

            foreach (var service in plan.Services)
            {
                connection.Execute(sqlService, new 
                { 
                    PlanId = planId, 
                    ServiceId = service.ServiceId, 
                    Quantity = service.Quantity 
                }, transaction);
            }

            // 3. Если всё ок — сохраняем
            transaction.Commit();
            _logger.LogInformation("План лечения и его услуги успешно сохранены");
        }
        catch (Exception ex)
        {
            // Если ошибка — отменяем всё
            transaction.Rollback(); 
            _logger.LogError(ex, "Ошибка при создании плана лечения. Транзакция отменена.");
            throw;
        }
    }

    public void Delete(int id)
    {
        _logger.LogInformation("Удаление плана лечения с ID {Id}", id);
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"DELETE FROM ""TreatmentPlans"" WHERE ""Id"" = @Id";
            connection.Execute(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении плана лечения");
            throw;
        }
    }

    public IEnumerable<TreatmentPlan> Read()
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            var sql = @"SELECT * FROM ""TreatmentPlans""";
            return connection.Query<TreatmentPlan>(sql);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении планов лечения");
            throw;
        }
    }
}