using System;

namespace CSharpReview
{
    public class CallRouter
    {
        public void Connect(Person caller, Person receiver)
        {
            Console.WriteLine($"CallRouter: Connecting {caller.Name} to {receiver.Name}");
            Console.WriteLine($"Call connected! {caller.Name} and {receiver.Name} are now talking.");
        }
    }
}
