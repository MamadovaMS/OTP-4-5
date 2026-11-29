namespace Lab4_Polyclinic.Logging;

public interface ILogger<T>
{
    void Information(string message);
    void Error(Exception exception, string message);
}
