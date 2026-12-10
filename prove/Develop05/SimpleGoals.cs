public class SimpleGoal : Goal
{
    private bool _completed;

    public SimpleGoal(string name, string description, int points) : base(name, description, points)
    {
        _completed = false;
    }
    public override bool Completed()
    {
        return _completed;
    }
    public override void RecordEvent()
    {
        _completed = true;

    }
    public override string SaveGoal()
    {
        return $"SimpleGoal:{GetName()},{GetDescription()},{GetPoints()},{Completed()}";
    }
    public override int GetPoints()
    {
        if (Completed())
        {
            return 0;
        }
        else
        {
            return base.GetPoints();
        }
    }

}
