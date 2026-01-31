using System;

namespace PaymentSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Ask for input
            Console.WriteLine("Enter amount to pay:");
            string moneyInput = Console.ReadLine();

            // Safety check: Make sure it's a number
            if (!double.TryParse(moneyInput, out double money))
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            Console.WriteLine("Select payment method: 1) Credit Card 2) PayPal 3) Bitcoin");
            string option = Console.ReadLine();

            // 2. CREATE THE EMPTY CONTAINER FIRST (Crucial Step!)
            IPayment paymentMethod = null;

            // 3. FILL THE CONTAINER
            if (option == "1")
            {
                paymentMethod = new CreditCard();
            }
            else if (option == "2")
            {
                paymentMethod = new PayPal();
            }
            else
            {
                Console.WriteLine("Invalid option selected.");
                return;
            }

            // 4. USE THE CONTAINER
            // Because of the interface, we don't care if it's PayPal or Card.
            // We just know it has a .ProcessPayment() button.
            paymentMethod.ProcessPayment(money);
        }
    }

    // 1. THE INTERFACE (The Contract)
    // "I" stands for Interface. It's a naming convention.
    interface IPayment
    {
        void ProcessPayment(double amount);
    }

    // 2. THE IMPLEMENTATION
    // Notice we interpret IPayment, we don't "inherit" it.
    class CreditCard : IPayment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Verifying Card... processing ${amount}");
        }
    }

    // 3. TODO: Create the PayPal class that implements IPayment
    class PayPal : IPayment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Logging into PayPal... processing ${amount}");
        }
    }
    class Bitcoin : IPayment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing Bitcoin payment of ${amount}");
        }
    }
}