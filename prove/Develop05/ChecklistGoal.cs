class ChecklistGoal : BaseGoal
{
    private int _numberOfCompletions;
    private int _maxGoals;
    private int _bonusPoints;

    public ChecklistGoal(string name, string description, int points, bool complete,
                                                int completions, int max, int bonus)
                                : base(name, description, points, complete, "Checklist")
    {
        _numberOfCompletions = completions;
        _maxGoals = max;
        _bonusPoints = bonus;
    }
    public ChecklistGoal() : base("Checklist")
    {
        _numberOfCompletions = 0;
        ObtainMaxGoal();
        ObtainBonusPoints();
    }

    private void ObtainMaxGoal()
    {
        _maxGoals = ReadInt("Times to complete: ");
    }

    private void ObtainBonusPoints() 
    {
        _bonusPoints = ReadInt("Bonus points on completion: ");
    }

    public override int RecordEvent()
    {
        if (IsComplete()) return 0;
        _numberOfCompletions++;
        int earned = GetPoints();
        if (_numberOfCompletions >= _maxGoals)
        {
            MarkComplete();
            earned += _bonusPoints;
        }
        return earned;
    }

    public override string GetConsoleString()
    {
        return $"{base.GetConsoleString()} - Completed {_numberOfCompletions}/{_maxGoals} times";   
    }

    public override string GetFileSystemString()
    {
        return $"{base.GetFileSystemString()}|{_numberOfCompletions}|{_maxGoals}|{_bonusPoints}";
    }
}