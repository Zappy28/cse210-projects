class Menu
{
    public int DisplayMenu()
    {
        Console.WriteLine("\n1. Create goal\n2. List goals\n3. Save\n4. Load\n5. Record event\n6. Quit");
        Console.Write("Choice: ");
        int.TryParse(Console.ReadLine(), out int c);
        return c;
    }

    public int DisplayCreateGoalMenu()
    {
        Console.WriteLine("1. Simple\n2. Eternal\n3. Checklist\n4. Negative (Bad Habit)");
        Console.Write("Type: ");
        int.TryParse(Console.ReadLine(), out int c);
        return c;
    }
}