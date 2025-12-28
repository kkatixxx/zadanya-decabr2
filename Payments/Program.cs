

namespace Payments
{
    interface IPayment { void Pay(decimal amount); }

    class CashPayment : IPayment
    {
        public void Pay(decimal amount) =>
            Console.WriteLine($"Cash Payment: {amount}");
    }

    class CardPayment : IPayment
    {
        public void Pay(decimal amount) =>
            Console.WriteLine($"Card Payment: {amount}");
    }

    class Program
    {
        static void Main()
        {
            IPayment payment = new CashPayment();
            payment.Pay(500);
        }
    }
}