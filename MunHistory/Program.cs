

namespace MunHistory
{
    delegate int Operation(int a, int b);

    class Calculator
    {
        public static int Add(int a, int b) => a + b;
        public static int Multiply(int a, int b) => a * b;
    }

    class Program
    {
        static void Main()
        {
            Operation op;

            op = Calculator.Add;
            Console.WriteLine(op(2, 3));   // 5

            op = Calculator.Multiply;
            Console.WriteLine(op(2, 3));   // 6
        }
    }
}