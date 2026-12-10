using System;

public class EternalGoal : Goal
{
    private int _counter = 0; //used to track how many times eternal goal was completed
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override void RecordEvent()
    {
        _counter++;
    }

    public override bool Completed()
    {
        return false;
    }

    public override string GetStatus()
    {
        return $"[{_counter}] {GetName()} ({GetDescription()})"; 
    }

    public override string SaveGoal()
    {
        return $"EternalGoal:{GetName()},{GetDescription()},{GetPoints()}";
    }
}