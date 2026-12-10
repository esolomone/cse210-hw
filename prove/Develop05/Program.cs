using System;

class Program
{

    static void Main(string[] args)
    {

        List<Goal> goals = new List<Goal>();
        int score = 0;
        while(true){

            Console.Clear();
            Console.WriteLine("");
            Console.WriteLine($"You have {score} points.");
            Console.WriteLine("");
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.Write("Select a choice from the menu: ");


            int choice = int.Parse(Console.ReadLine());
            Console.Clear();

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Which type of goal would you like to create?");
                    Console.WriteLine("1. Simple Goal");
                    Console.WriteLine("2. Checklist Goal");
                    Console.WriteLine("3. Eternal Goal");
                    Console.Write("Select type: ");
                    int choice2 = int.Parse(Console.ReadLine());
                    Console.Clear();

                    Console.Write("What is the name of your goal? ");
                    string name = Console.ReadLine();
                    Console.Write("What is the description of your goal? ");
                    string description = Console.ReadLine();
                    Console.Write("How many points is your goal worth? ");
                    int points = int.Parse(Console.ReadLine());

                    if (choice2 == 1)
                    {
                        SimpleGoal newGoal = new SimpleGoal(name, description, points);
                        goals.Add(newGoal);
                    }
                    else if (choice2 == 2)
                    {
                        Console.Write("How many times does this goal need to be accomplished for a bonus? ");
                        int target = int.Parse(Console.ReadLine());
                        Console.Write("What is the bonus for accomplishing it that many times? ");
                        int bonus = int.Parse(Console.ReadLine());

                        ChecklistGoal newGoal = new ChecklistGoal(name, description, points, target, bonus);
                        goals.Add(newGoal);
                    }
                    else if (choice2 == 3)
                    {
                        EternalGoal newGoal = new EternalGoal(name, description, points);
                        goals.Add(newGoal);
                    }

                    string end = "Your goal was added!";
                    Console.CursorVisible = false;
                    foreach (char letter in end)
                    {
                        Console.Write(letter);
                        Thread.Sleep(50);
                    }
                    Thread.Sleep(750);
                    Console.CursorVisible = true;
                    break;

                case 2:
                    foreach (Goal item in goals)
                    {
                        Console.WriteLine(item.GetStatus());
                    }
                    Console.WriteLine("Press 'enter' to continue");
                    Console.ReadLine();
                    break;
                case 3:
                    string filename = "goals.txt";

                    using (StreamWriter outputFile = new StreamWriter(filename))
                    {
                        outputFile.WriteLine(score);
                        foreach (Goal item in goals)
                        {
                            outputFile.WriteLine(item.SaveGoal());
                        }
                    }

                    string end3 = "Goals saved to goals.txt!";
                    Console.CursorVisible = false;
                    foreach (char letter in end3)
                    {
                        Console.Write(letter);
                        Thread.Sleep(50);
                    }
                    Thread.Sleep(700);
                    break;
                case 4:
                    if (File.Exists("goals.txt"))
                    {
                        goals.Clear();

                        using (StreamReader reader = new StreamReader("goals.txt"))
                        {
                            score = int.Parse(reader.ReadLine());

                            string line;
                            while ((line = reader.ReadLine()) != null)
                            {
                                string[] parts = line.Split(':');
                                string[] values = parts[1].Split(',');

                                if (parts[0] == "SimpleGoal")
                                {
                                    SimpleGoal g = new SimpleGoal(values[0], values[1], int.Parse(values[2]));
                                    if (bool.Parse(values[3])) g.RecordEvent();
                                    goals.Add(g);
                                }
                                else if (parts[0] == "EternalGoal")
                                {
                                    goals.Add(new EternalGoal(values[0], values[1], int.Parse(values[2])));
                                }
                                else if (parts[0] == "ChecklistGoal")
                                {
                                    goals.Add(new ChecklistGoal(
                                        values[0], values[1], int.Parse(values[2]),
                                        int.Parse(values[3]), int.Parse(values[4]), int.Parse(values[5])
                                    ));
                                }
                            }
                        }
                        string end4 = "Goals Loaded from file!";
                        Console.CursorVisible = false;
                        foreach (char letter in end4)
                        {
                            Console.Write(letter);
                            Thread.Sleep(50);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No goals.txt found.");
                    }

                    Thread.Sleep(750);
                    Console.CursorVisible = true;
                    break;

                    case 5:
                        if (goals.Count == 0)
                        {
                            Console.WriteLine("No goals available to record.");
                        }
                        else
                        {
                            Console.WriteLine("The goals are:");
                            for (int i = 0; i < goals.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {goals[i].GetName()}");
                            }

                            Console.Write("Which goal did you accomplish? ");
                            int goalIndex = int.Parse(Console.ReadLine()) - 1;

                            if (goalIndex >= 0 && goalIndex < goals.Count)
                            {
                                int earned = goals[goalIndex].GetPoints();
                                goals[goalIndex].RecordEvent();
                                score += earned;

                                Console.WriteLine($"Congratulations! You have earned {earned} points!");
                                Console.WriteLine($"You now have {score} points.");
                            }
                            else
                            {
                                Console.WriteLine("Invalid selection.");
                            }
                        }

                        Console.WriteLine("Press 'enter' to continue");
                        Console.ReadLine();
                        break;
                case 6: 
                    return; 
            }

        }

    }

        
}

