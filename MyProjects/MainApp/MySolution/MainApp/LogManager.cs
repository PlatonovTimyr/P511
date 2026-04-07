using System;
using System.IO;

public class LogManager
{
    private static string logFilePath = "app.log";

    public static void WriteLog(string message)
    {
        string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
        File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
        Console.WriteLine(logEntry); // Вывод в консоль
    }
}
