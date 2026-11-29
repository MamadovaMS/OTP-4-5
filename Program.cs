// --- БИБЛИОТЕКИ ---
// Лабораторная работа 5 - Dapper, логи, транзакции
using Lab4_Polyclinic.Forms;
using Lab4_Polyclinic.Repositories;
using Lab4_Polyclinic.Repositories.Implementations;
using Lab4_Polyclinic.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging; // Стандартный логгер Microsoft
using Serilog;
using Serilog.Extensions.Logging; // Тут лежит SerilogLoggerProvider
using Unity;
using Unity.Lifetime;

// Говорим компилятору: "Если я пишу ILogger, я имею в виду логгер Microsoft, 
// а не тот, что лежит у меня в папке Lab4_Polyclinic.Logging"
using ILogger = Microsoft.Extensions.Logging.ILogger;
using ILoggerFactory = Microsoft.Extensions.Logging.ILoggerFactory;

namespace Lab4_Polyclinic;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(CreateContainer().Resolve<FormPolyclinic>());
    }

    private static IUnityContainer CreateContainer()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        // 1. Создаём логгер Serilog
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        // 2. Создаём фабрику логгеров Microsoft и подключаем к ней Serilog
        var loggerFactory = new LoggerFactory();
        loggerFactory.AddProvider(new SerilogLoggerProvider(Log.Logger)); 

        var container = new UnityContainer();

        // 3. Учим Unity создавать логгеры для наших репозиториев
        container.RegisterInstance<ILoggerFactory>(loggerFactory);
        
        // Эта строчка говорит: "Если попросят ILogger<ЛюбойКласс>, создай его через стандартный Logger<ЛюбойКласс>"
        container.RegisterType(typeof(ILogger<>), typeof(Logger<>)); 

        // 4. Регистрируем всё остальное
        container.RegisterInstance<IConfiguration>(configuration);
        container.RegisterType<IConnectionString, PostgresConnectionString>(new TransientLifetimeManager());
        container.RegisterType<IPatientRepository, PatientRepository>(new TransientLifetimeManager());
        container.RegisterType<IDoctorRepository, DoctorRepository>(new TransientLifetimeManager());
        container.RegisterType<IMedicalServiceRepository, MedicalServiceRepository>(new TransientLifetimeManager());
        container.RegisterType<IAppointmentRepository, AppointmentRepository>(new TransientLifetimeManager());
        container.RegisterType<ITreatmentPlanRepository, TreatmentPlanRepository>(new TransientLifetimeManager());

        return container;
    }
}