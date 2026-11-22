class Goals
{
    private List<BaseGoal> _goals = new List<BaseGoal>();
    private int _totalScore = 0;

    public void AddGoal(BaseGoal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayScore()
    {
        Console.WriteLine($"Score: {_totalScore}");
    }

    public void DisplayGoals()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetConsoleString()}");
        }
    }

    public void RecordEvent()
    {
        DisplayGoals();
        Console.Write("Which goal did you accomplish? ");

        //HAD TO USE GOOGLE/AI TO HELP WITH JUST THIS LINE!!!, TUTORING CENTER/HELP LAB WAS CLOSED AND WAS CONFUSED
        if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= _goals.Count)
        {
            int earned = _goals[choice - 1].RecordEvent();
            _totalScore += earned; 
            Console.WriteLine($"You earend {earned} points!");
        }
        else Console.WriteLine("Invalid choice.");
    }

    private string ObtainFileName(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public void SaveGoals()
    {
        string file = ObtainFileName("Filename to save to: ");
        using (StreamWriter w = new StreamWriter(file))
        {
            w.WriteLine(_totalScore);
            foreach (BaseGoal g in _goals)
            {
                w.WriteLine(g.GetFileSystemString());
            }
        }
    }


    public void LoadGoals()
    {
        string file = ObtainFileName("Filename to load: ");
        if (!File.Exists(file))
        {
            Console.WriteLine("File could not be found");
            return;
        }

        string[] lines = File.ReadAllLines(file);
        _totalScore = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] p = lines[i].Split('|');
            string name = p[1], desc = p[2];

            int points = int.Parse(p[3]);
            bool done = bool.Parse(p[4]);

            switch (p[0])
            {
                case "Simple":
                    _goals.Add(new SimpleGoal(name, desc, points, done)); 
                    break;

                case "Eternal":
                    _goals.Add(new EternalGoal(name, desc, points, done, int.Parse(p[5]))); 
                    break;

                case "Checklist":
                    _goals.Add(new ChecklistGoal(name, desc, points, done,
                        int.Parse(p[5]), int.Parse(p[6]), int.Parse(p[7]))); 
                        break;
                
                case "Negative":
                    _goals.Add(new NegativeGoal(name, desc, points, done, int.Parse(p[5]))); 
                    break;
            }
        }
    }
}