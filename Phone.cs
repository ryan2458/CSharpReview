namespace CSharpReview
{
    public class Phone
    {
        public string PhoneNumber { get; }
        public bool IsRinging { get; private set; }

        public Phone(string phoneNumber)
        {
            PhoneNumber = phoneNumber;
            IsRinging = false;
        }

        public void Ring()
        {
            IsRinging = true;
            Console.WriteLine($"Phone {PhoneNumber} is ringing...");
        }

        public void StopRinging()
        {
            IsRinging = false;
            Console.WriteLine($"Phone {PhoneNumber} stopped ringing.");
        }

        public void Call(string targetNumber)
        {
            Console.WriteLine($"Calling {targetNumber} from {PhoneNumber}...");
        }
    }
}
