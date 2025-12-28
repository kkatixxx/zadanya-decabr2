
namespace DogIsAnimal
{
    class Animal { public void Eat() => Console.WriteLine("Eating"); }
    class Dog : Animal { public void Bark() => Console.WriteLine("Barking"); }

    class Program
    {
        static void Main()
        {
            Animal animal = new Dog();
            
            Dog dog1 = (Dog)animal; // Explicit cast - valid
            dog1.Bark();

            Dog? dog2 = animal as Dog; // 'as' operator - valid

            if (dog2 != null)
                dog2.Bark();
            else
                Console.WriteLine("Conversion failed");
        }
    }
}