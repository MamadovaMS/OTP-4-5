// --- БИБЛИОТЕКИ (инструменты) ---
using Dapper; // Наш главный помощник для работы с SQL
using Lab4_Polyclinic.Entities; // Сущность Пациента
using Lab4_Polyclinic.Repositories.Interfaces; // Правила (интерфейс)
using Microsoft.Extensions.Logging; // Для записи логов (Лаба 5)
using Npgsql; // Драйвер для подключения к PostgreSQL

namespace Lab4_Polyclinic.Repositories.Implementations;

// --- КЛАСС: Репозиторий Пациентов ---
// Зачем нужен: Это "переводчик" между формой и базой данных.
// Форма просит: "Дай всех пациентов", он пишет SQL: "SELECT * FROM Patients".
public class PatientRepository : IPatientRepository
{
    // --- ПЕРЕМЕННЫЕ ---
    private readonly IConnectionString _connectionString; // Строка подключения (адрес базы)
    private readonly ILogger<PatientRepository> _logger; // Логгер (записывает, что мы делали)

    // --- КОНСТРУКТОР ---
    // Unity (наш контейнер) сам подставит сюда строку подключения и логгер, когда будет создавать этот класс.
    public PatientRepository(IConnectionString connectionString, ILogger<PatientRepository> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    // --- МЕТОД: Создать (Добавить) ---
    // Зачем нужен: Вставляем новую строчку в таблицу Пациенты.
    public void Create(Patient patient)
    {
        _logger.LogInformation("Попытка добавить пациента"); // Пишем в лог
        
        try
        {
            // Открываем соединение с базой (как трубку телефона берем)
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            
            // Пишем SQL команду. Обрати внимание на кавычки "" - они нужны, т.к. таблицы в Postgres созданы с большими буквами.
            var sql = @"INSERT INTO ""Patients"" (""FullName"") VALUES (@FullName)";
            
            // Dapper берет объект patient, находит в нем свойство FullName и подставляет вместо @FullName
            connection.Execute(sql, patient); 
        }
        catch (Exception ex)
        {
            // Если база ругнулась (например, нет связи) - пишем ошибку в лог и пробрасываем наверх
            _logger.LogError(ex, "Ошибка при добавлении пациента");
            throw;
        }
    }

    // --- МЕТОД: Обновить (Редактировать) ---
    // Зачем нужен: Меняем ФИО у пациента, который уже есть в базе (по его Id).
    public void Update(Patient patient)
    {
        _logger.LogInformation("Попытка обновить пациента");
        
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            
            // SQL: Обнови таблицу Пациенты, установи новое ФИО, где Id совпадает.
            var sql = @"UPDATE ""Patients"" SET ""FullName"" = @FullName WHERE ""Id"" = @Id";
            connection.Execute(sql, patient);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении пациента");
            throw;
        }
    }

    // --- МЕТОД: Удалить ---
    // Зачем нужен: Удаляем строку из базы по номеру (Id).
    public void Delete(int id)
    {
        _logger.LogInformation("Попытка удалить пациента с ID: {Id}", id);
        
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            
            // SQL: Удали из таблицы Пациенты, где Id равен нашему id.
            var sql = @"DELETE FROM ""Patients"" WHERE ""Id"" = @Id";
            
            // Передаем id через анонимный объект new { Id = id }
            connection.Execute(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении пациента");
            throw;
        }
    }

    // --- МЕТОД: Прочитать одного (по Id) ---
    // Зачем нужен: Когда нажимаем "Редактировать", нам надо достать данные этого пациента, чтобы заполнить поля.
    public Patient ReadById(int id)
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            
            var sql = @"SELECT * FROM ""Patients"" WHERE ""Id"" = @Id";
            
            // QuerySingle - значит "достань ровно одну запись". Dapper сам превратит строку из базы в объект Patient.
            return connection.QuerySingle<Patient>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении пациента по ID");
            throw;
        }
    }

    // --- МЕТОД: Прочитать всех ---
    // Зачем нужен: Когда открываем форму со списком, нам надо показать всех пациентов.
    public IEnumerable<Patient> ReadAll()
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
            
            // SQL: Достань ВСЕ строки из таблицы.
            var sql = @"SELECT * FROM ""Patients""";
            
            // Query - достает список (много записей) и превращает каждую в объект Patient.
            return connection.Query<Patient>(sql);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении списка пациентов");
            throw;
        }
    }
}