abstract class BaseGoal
{
    private string _name;
    private string _description;
    private int _points;
    private bool _complete;
    private string _goalType;

    protected BaseGoal(string name, string description, int points, bool complete, string goalType)
    {
        _name = name;
        _description = description;
        _points = points;
        _complete = complete;
        _goalType = goalType;
    }

    protected BaseGoal(string goalType)
    {
        SetName();
        SetDescription();
        SetPoints();
        _complete = false;
        _goalType = goalType;
    }

    protected static int ReadInt(string prompt)
    {
        int value;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out value))
            Console.Write("Enter a whole number: ");
        return value;
    }

    protected int GetPoints()
    {
        return _points;
    }

    protected bool IsComplete()
    {
        return _complete;
    }

    protected int MarkComplete()
    {
        _complete = true;
        return _points; 
    }

    private void SetName()
    {
        Console.Write("What is the name of your goal: ");
        _name = Console.ReadLine();
    }

    private void SetDescription()
    {
        Console.Write($"What is the description of {_name} goal: ");
        _description = Console.ReadLine();
    }

    private void SetPoints()
    {
        _points = ReadInt($"What is the points for {_name} goal: ");
    }

    public virtual string GetConsoleString()
    {
        string completeString = " ";

        if (_complete)
        {
            completeString = "X";
        }
        return $"[{completeString}] {_goalType} Goal Name: {_name}, Description: {_description}, Points: {_points}";
    }

    public virtual string GetFileSystemString()
    {
        return $"{_goalType}|{_name}|{_description}|{_points}|{_complete}";
    }

    public abstract int RecordEvent();
    
}