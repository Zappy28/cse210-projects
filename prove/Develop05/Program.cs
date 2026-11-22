//Exceeding requirements
//To exceed the requirements of this project I added a new goal type that is a negative goal. 
//If the user checks off this goal it subtracts the points instead of adding them. 


class Program
{
    
    static void Main(string[] args)
    {
        Goals goals = new Goals();
        Menu menu = new Menu();
        int choice = 0;

        while (choice != 6)
        {
            goals.DisplayScore();
            
            choice = menu.DisplayMenu();


            switch (choice)
            {
                case 1:
                    switch (menu.DisplayCreateGoalMenu())
                    {
                        case 1: 
                            goals.AddGoal(new SimpleGoal()); 
                            break;
                        case 2: 
                            goals.AddGoal(new EternalGoal()); 
                            break;
                        case 3: 
                            goals.AddGoal(new ChecklistGoal()); 
                            break;
                        case 4:
                            goals.AddGoal(new NegativeGoal()); 
                            break;
                    }
                    break;
                case 2: 
                    goals.DisplayGoals(); 
                    break;

                case 3: 
                    goals.SaveGoals(); 
                    break;

                case 4: 
                    goals.LoadGoals(); 
                    break;

                case 5: 
                    goals.RecordEvent(); 
                    break;
            }
        }
    }
}