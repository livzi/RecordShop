namespace RecordShop.Loggers;

public class ConsoleLogger : IRSLogger
{
    public void Log(string message) => 
        Console.WriteLine(message);
}
