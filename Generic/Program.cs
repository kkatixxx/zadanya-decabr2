

namespace Generic
{
    class Storage<T>
    {
        private T? _value;

        public void Set(T value) => _value = value;
        public T? Get() => _value;
    }

    class Program
    {
        static void Main()
        {
            Storage<int> intStorage = new Storage<int>();
            intStorage.Set(42);
            Console.WriteLine(intStorage.Get());

            Storage<string> stringStorage = new Storage<string>();
            stringStorage.Set("Hello");
            Console.WriteLine(stringStorage.Get());

            PrintType(10);
            PrintType("test");
            PrintType(3.14);
        }

        public static void PrintType<T>(T value) =>
            Console.WriteLine($"Type: {typeof(T)}, Value: {value}");
    }
}