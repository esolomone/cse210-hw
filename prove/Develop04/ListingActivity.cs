using System.Collections.Generic;
class ListingActivity : Activity
{
    private string[] _prompts = 
    {"Who are people you appreciate?"
    ,"What are personal strengths of yours?"
    ,"Who are people that you have helped this week?"
    ,"When have you felt the Holy Ghost this month?"
    ,"Who are some of you personal heroes?"};

    private List<string> _responses = new List<string>();
    Random _random = new Random();
    public ListingActivity() : base("Listing Activity", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
    }

    private string GetPrompt()
    {
        int i = _random.Next(_prompts.Length);
        return _prompts[i];
    }

    public void Run()
    {
        StartMessage();
        Console.Write(GetPrompt());
        ShowTimer(3,7);
        DateTime futureTime = DateTime.Now.AddSeconds(GetDuration());
        while (DateTime.Now < futureTime)
        {
            Console.Clear();
            Console.WriteLine("Enter an answer:");
            string response = Console.ReadLine();
            _responses.Add(response);
        }
        Console.Write($"You entered {_responses.Count} responses!");
        ShowTimer(3,7);
        EndMessage();
    }




    

}