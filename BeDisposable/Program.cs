
namespace BeDisposable
{
    class FileLogger : IDisposable
    {
        public FileLogger() => 
            Console.WriteLine("File open");

        public void Dispose() =>
            Console.WriteLine("File close (Dispose called)");
        
        public void Test() => Console.WriteLine("Test");
    }

    class Program
    {
        static void Main()
        {
            using (FileLogger logger = new())
            {
                Console.WriteLine("Working with file");
                logger.Test();
            }
        }
    }
}