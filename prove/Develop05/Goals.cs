public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    
    public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points; 
    }

    public string GetName()
    {
        return _name;
    }
    public string GetDescription()
    {
        return _description;
    }
    public virtual int GetPoints()
    {
        return _points;
    }
    public virtual bool Completed()
    {
        return false;
    }
    public virtual string GetStatus()
    {
        string status;
        if (Completed())
        {
            status = $"[X] {GetName()} ({GetDescription()})";
        }
        else
        {
            status = $"[ ] {GetName()} ({GetDescription()})";
        }
        return status; 
    }
    public abstract void RecordEvent();
    public abstract string SaveGoal();



}