using System;

public static class AppConfig
{
    public static string ConnectionString { get; } =
        "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;";
}

public class Logger
{
    public void Log(string level, string message)
    {
        Console.WriteLine($"{level.ToUpper()}: {message}");
    }
}

public class DatabaseService
{
    public void Connect()
    {
        Console.WriteLine($"Подключение к базе данных: {AppConfig.ConnectionString}");
        // Логика подключения...
    }
}

public class LoggingService
{
    public void Log(string message)
    {
        Console.WriteLine($"Запись лога в базу: {AppConfig.ConnectionString} → {message}");
        // Логика записи в базу...
    }
}

class Program
{
    static void Main()
    {
        var logger = new Logger();
        logger.Log("info", "Приложение запущено");
        logger.Log("warning", "Это предупреждение");
        logger.Log("error", "Произошла ошибка");

        var dbService = new DatabaseService();
        dbService.Connect();

        var logService = new LoggingService();
        logService.Log("Сохранён лог в базу данных");

        Console.ReadLine();
    }
}
