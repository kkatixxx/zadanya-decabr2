

namespace Animals
{
    class Animal(string name)
    {
        public string Name = name;

        public virtual void Speak() {}
    }

    class Dog(string name) : Animal(name)
    {
        public override void Speak() =>
            Console.WriteLine($"Dog says: Woof!");
    }

    class Program
    {
        static void Main()
        {
            Animal myDog = new Dog("Aqtós");
            myDog.Speak();
        }
    }
}