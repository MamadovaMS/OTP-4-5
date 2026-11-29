using Serilog;

namespace Lab4_Polyclinic.Logging;

public class SerilogLogger<T> : ILogger<T>
{
    private readonly Serilog.ILogger _logger = Log.ForContext<T>();

    public void Information(string message) => _logger.Information(message);

    public void Error(Exception exception, string message) => _logger.Error(exception, message);
}
