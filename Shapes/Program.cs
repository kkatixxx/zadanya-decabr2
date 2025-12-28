
namespace Shapes
{
    abstract class Shape
    {
        public abstract double GetArea();
    }

    class Rectangle : Shape
    {
        public override double GetArea() => 1;
    }

    class Program
    {
        static void Main()
        {
            Shape myShape = new Rectangle();
            Console.WriteLine($"Area: {myShape.GetArea()}");
        }
    }
}