using System;

class Program
{
    static void Main(string[] args)
    {

        ReflectionActivity RA1 = new ReflectionActivity();
        BreathingActivity BA1 = new BreathingActivity();
        ListingActivity LA1 = new ListingActivity();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Main Menu");
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Listing Activity");
            Console.WriteLine("3. Reflection Activity");
            Console.Write("Choose an activity: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    BA1.Run();
                    break;
                case 2: 
                    LA1.Run();
                    break;
                case 3:
                    RA1.Run();
                    break;
                default:
                    Console.WriteLine("Please choose valid option");
                    continue;
            }
        }

    }
}
