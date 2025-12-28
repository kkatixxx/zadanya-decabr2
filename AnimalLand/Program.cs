

namespace AnimalLand
{
    abstract class Animal { public abstract void Speak(); }

    class Dog : Animal { public override void Speak() => Console.WriteLine("Woof!"); }
    class Cat : Animal { public override void Speak() => Console.WriteLine("Meow!"); }

    class Program
    {
        static void Main()
        {
            List<Animal> animals =
            [
                new Dog(),
                new Cat(),
                new Dog()
            ];

            foreach (var animal in animals)
                animal.Speak();
        }
    }
}