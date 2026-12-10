class Activity
{
    private string _name;
    private string _description;
    private int _duration;
    

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;

    }

    public void ShowTimer(int time, int span)
    {
        DateTime futureTime = DateTime.Now.AddSeconds(time);
        Console.CursorVisible = false;
        while(DateTime.Now < futureTime)
        {
            for (int i = span; i > 0 && DateTime.Now < futureTime; i--)
            {
                // Console.Write("\b \b ");
                Console.Write("|");
                Thread.Sleep(50);
                Console.Write("\b \b "); 
                Console.Write("/"); 
                Thread.Sleep(50);
                Console.Write("\b \b "); 
                Console.Write("-"); 
                Thread.Sleep(50);
                Console.Write("\b \b ");
                Console.Write("\\"); 
                Thread.Sleep(50);
                Console.Write("\b \b ");
            }
            for (int i = span; i > 0 && DateTime.Now < futureTime; i--)
            {
                Console.Write("|");
                Thread.Sleep(50);
                Console.Write("\b \b\b");
                Console.Write("\\"); 
                Thread.Sleep(50);
                Console.Write("\b \b\b"); 
                Console.Write("-"); 
                Thread.Sleep(50);
                Console.Write("\b \b\b");
                Console.Write("/"); 
                Thread.Sleep(50);
                Console.Write("\b \b\b");     
            }
        }
        Console.CursorVisible = true;
        Console.Write("\r");
    }

    public void StartMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welctome to the {_name}\n\n{_description}\n");
        Console.Write("How long would you like the duration for this activity to be? ");
        _duration = int.Parse(Console.ReadLine());
        Console.Write("Get Ready! ");
        ShowTimer(3, 3);
        Console.Clear();
    }
    // private string EndMessage(string duration, string name)
    // {
    //     Well done!!

    // }
    public void SetDuration(int duration)
    {
        _duration = duration;
    }
    public int GetDuration()
    {
        return _duration;
    }
    public string GetName()
    {
        return _name;
    }
    public void EndMessage()
    {
        Console.Clear();
        string end = "Well Done!";
        Console.CursorVisible = false;
        foreach(char letter in end)
        {
            Console.Write(letter);
            Thread.Sleep(100);
        }
        Thread.Sleep(200);
        Console.WriteLine("\r");
        Console.WriteLine($"You have completed {GetDuration()} seconds of the {GetName()}.");
        Thread.Sleep(2000);
        Console.CursorVisible = true;
    }



}