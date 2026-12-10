using System;
using System. Collections.Generic;

class BreathingActivity : Activity
{

    public BreathingActivity() : base("Breathing Activity","This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus your breathing")
    {
    }
    public void Run()
    {
        DateTime futureTime = DateTime.Now.AddSeconds(GetDuration());
        StartMessage();
        Console.Clear();
        Console.WriteLine("Breathe in                   Breathe out");
        ShowTimer(GetDuration(), 10);
        Console.Clear();
        EndMessage();

    }

}