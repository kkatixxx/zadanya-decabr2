
namespace Sealed
{
    sealed class FinalReport
    {
        public void Show() => Console.WriteLine("Final report");
    }

    // Error
    // 'ExtendedReport': cannot derive from sealed type 'FinalReport' (CS0509)
    // class ExtendedReport : FinalReport {}
}