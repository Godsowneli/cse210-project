
using System;

class Program
{

    // Creativity Feature: Achievement Levels reward users with titles
// such as Beginner, Disciple, Champion, Master, and Eternal Legend
// as they earn more points.
    static void Main(string[] args)
    {
       Console.WriteLine("Hello World! This is the EternalQuest Project.");

        GoalManager manager = new GoalManager();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== ETERNAL QUEST =====");
            manager.DisplayScore();

            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Quit");

            Console.Write("\nSelect a choice: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    CreateGoal(manager);
                    break;

                case "2":
                    manager.ListGoals();
                    break;

                case "3":
                    manager.ListGoals();
                    Console.Write("\nWhich goal did you accomplish? ");
                    int goalNumber = ReadNumber();
                    manager.RecordEvent(goalNumber);
                    break;

                case "4":
                    Console.Write("Enter filename to save: ");
                    string saveFile = Console.ReadLine() ?? "goals.txt";
                    manager.SaveGoals(saveFile);
                    break;

                case "5":
                    Console.Write("Enter filename to load: ");
                    string loadFile = Console.ReadLine() ?? "goals.txt";
                    manager.LoadGoals(loadFile);
                    break;

                case "6":
                    running = false;
                    Console.WriteLine("Keep going! Every good choice moves you forward.");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nChoose the type of goal:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Select a goal type: ");
        string choice = Console.ReadLine() ?? "";

        Console.Write("Enter goal name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter goal description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Enter points for this goal: ");
        int points = ReadNumber();

        if (choice == "1")
        {
            SimpleGoal goal = new SimpleGoal(name, description, points);
            manager.CreateGoal(goal);
        }
        else if (choice == "2")
        {
            EternalGoal goal = new EternalGoal(name, description, points);
            manager.CreateGoal(goal);
        }
        else if (choice == "3")
        {
            Console.Write("How many times must you complete this goal? ");
            int target = ReadNumber();

            Console.Write("Enter the bonus points: ");
            int bonus = ReadNumber();

            ChecklistGoal goal = new ChecklistGoal(
                name, description, points, target, bonus
            );

            manager.CreateGoal(goal);
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
        }
    }

    static int ReadNumber()
    {
        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int number) && number >= 0)
            {
                return number;
            }

            Console.Write("Please enter a valid number: ");
        }
    }
}
