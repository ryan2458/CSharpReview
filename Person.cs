namespace CSharpReview
{
    public delegate void PickupEventHandler(object sender, PickupEventArgs e);

    public class PickupEventArgs : EventArgs
    {
        public Person Caller { get; set; }

        public PickupEventArgs(Person caller)
        {
            Caller = caller;
        }
    }

    public class Person
    {
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Phone Phone { get; set; }

        public event PickupEventHandler? OnPickup;

        public Person(string name, DateTime dateOfBirth, string phoneNumber)
        {
            Name = name;
            DateOfBirth = dateOfBirth;
            Phone = new Phone(phoneNumber);
        }

        public void CallPerson(Person otherPerson)
        {
            Console.WriteLine($"\n{Name} is calling {otherPerson.Name}...");
            Phone.Call(otherPerson.Phone.PhoneNumber);
            otherPerson.ReceiveCall(this);
        }

        public void ReceiveCall(Person caller)
        {
            Phone.Ring();
            Console.WriteLine($"{Name}'s phone is ringing!");
            Pickup(caller);
        }

        public void Pickup(Person caller)
        {
            Phone.StopRinging();
            Console.WriteLine($"{Name} picked up the phone!");
            
            // Raise the OnPickup event
            OnPickup?.Invoke(this, new PickupEventArgs(caller));
        }
    }
}
