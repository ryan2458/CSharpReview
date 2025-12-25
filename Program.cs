using System.Globalization;

namespace CSharpReview
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Primer: Events & Delegates Example ===\n");

            CallRouter router = new CallRouter();

            Person alice = new Person("Alice", new DateTime(1990, 5, 15), "555-0101");
            Person bob = new Person("Bob", new DateTime(1985, 8, 22), "555-0102");

            bob.OnPickup += (sender, e) =>
            {
                Person receiver = (Person)sender;
                router.Connect(e.Caller, receiver);
            };

            alice.CallPerson(bob);

            Console.WriteLine("\n--- Creating another scenario ---\n");

            Person charlie = new Person("Charlie", new DateTime(1995, 3, 10), "555-0103");

            charlie.OnPickup += (sender, e) =>
            {
                Person receiver = (Person)sender;
                router.Connect(e.Caller, receiver);
            };

            bob.CallPerson(charlie);

            Console.WriteLine("\n=== Example Complete ===");
        }
    }
}
