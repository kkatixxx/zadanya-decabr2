

namespace GoodLog
{
    interface ILogger { void Log(string message) => Console.WriteLine($"[LOG]: {message}"); }

    class DefaultLogger : ILogger { }

    class LoveLogger : ILogger
    {
        public void Log(string message) =>
            Console.WriteLine($"[LOVE LOG]: {message}");
    }

    class Program
    {
        static void Main()
        {
            ILogger basicLogger = new DefaultLogger();
            basicLogger.Log("System Initialized");

            ILogger loveLogger = new LoveLogger();
            loveLogger.Log("Sen jáne men");
        }
    }
}