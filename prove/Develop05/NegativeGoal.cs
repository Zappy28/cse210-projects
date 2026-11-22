class NegativeGoal : BaseGoal
{
    private int _timesRecorded;

    public NegativeGoal(string name, string description, int points, bool complete, int timesRecorded)
        : base(name, description, points, complete, "Negative")
    {
        _timesRecorded = timesRecorded;
    }
    public NegativeGoal() : base("Negative")
    {
        _timesRecorded = 0;
    }

    public override int RecordEvent()
    {
        _timesRecorded++;
        return -GetPoints();
    }

    public override string GetConsoleString()
    {
        return $"{base.GetConsoleString()} - Slipped {_timesRecorded} times (loses points each time)";
    }

    public override string GetFileSystemString()
    {
        return $"{base.GetFileSystemString()}|{_timesRecorded}";
    }
}