
namespace PrintReport
{
    interface IPrintable { void Print(); }

    class Report : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printing Report...");
            Console.WriteLine("Report Printed Successfully.");
        }
    }

    class Program
    {
        static void Main()
        {
            var report = new Report();
            report.Print();
        }
    }
}