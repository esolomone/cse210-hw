using System;
using System. Collections.Generic;

class ReflectionActivity : Activity
{
    private string[] _prompts = 
    {"Think of a time you stood up for someone else"
    ,"Think of a time when you overcame a difficult task."
    ,"Think of a time you helped someone in need."
    ,"Think of a time when you had to sacrifice something you wanted, for some else's sake."};
    private string[] _prompts2 = 
    {"How did you feel about yourself afterwards?"
    ,"How did you feel before you did it?"
    ,"What did you learn from this experience?"
    ,"What did you learn about yourself?"
    ,"What were the consequences of this experience?"};
    private Random _random = new Random();


    public ReflectionActivity() : base("Reflection Activity","This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
    }
    private string GetFirstPrompt()
    {
        int i = _random.Next(_prompts.Length);
        return _prompts[i];
    }
    private string GetSecondPrompt()
    {
        int i = _random.Next(_prompts2.Length);
        return _prompts2[i];
    }
    public void Run()
    {
        StartMessage();
        Console.Clear();
        Console.Write(GetFirstPrompt());
        ShowTimer(GetDuration()/2, 3);
        Console.Write(GetSecondPrompt());
        ShowTimer(GetDuration()/2, 3); 
        Console.Clear();
        EndMessage();

    }

}