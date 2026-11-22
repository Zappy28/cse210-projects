class SimpleGoal : BaseGoal
{
    public SimpleGoal(string name, string description, int points, bool complete)
        : base(name, description, points, complete, "Simple") { }

    public SimpleGoal() : base("Simple")
    {
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        } 
            
        return MarkComplete();
    }
}