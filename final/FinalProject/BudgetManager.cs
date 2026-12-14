public class BudgetManager
{
private List<Transaction> _transactions = new List<Transaction>();
public void AddTransaction()
    {
        Console.Clear();
        Console.WriteLine("What type of transaction?");
        Console.WriteLine("1. Add Expense");
        Console.WriteLine("2. Add Income");
        Console.WriteLine("3. Cancel");
        int choice = int.Parse(Console.ReadLine());
        switch(choice)
        {
            case 1:
                Console.Clear();
                Console.WriteLine("Which type of expense?");
                Console.WriteLine("1. Misc");
                Console.WriteLine("2. Food/Household");
                Console.WriteLine("3. Fuel/Car Maintenance");
                Console.WriteLine("4. Entertainment");
                Console.WriteLine("5. Subscription");
                Console.WriteLine("6. Monthly Bill");
                Console.WriteLine("7. Cancel");
                int choice2 = int.Parse(Console.ReadLine());
                List<string> type = new List<string>();
                type = ["Misc", "Food/Household", "Fuel/Car", "Entertainment", "Subscription", "Monthly Bill"];                
                switch (choice2)
                {
                    case >= 1 and <= 4: 
                        Console.Clear();
                        Console.WriteLine();
                        _transactions.Add(new Transaction(type[choice2-1]));
                        Animate("Expense Added!");
                        Console.Clear();
                        break;

                    case 5:
                    _transactions.Add(new Subscription(type[choice2-1]));
                    Animate(type[choice2-1]);
                    break;

                    case 6:
                    _transactions.Add(new MonthlyBill(type[choice2-1]));
                    Animate(type[choice2-1]);
                    break;
                    case 7:
                        break;
                    default:
                        break;
                }

                break;
            case 2:
                _transactions.Add(new Income("Income"));
                break;
            default:
                break;

        }


    }
public void SortByDate()
    {
    _transactions.Sort((a, b) => DateTime.Parse(b.GetDate()).CompareTo(DateTime.Parse(a.GetDate())));
    }
public void Animate(string word)
    {
        Console.Clear();
        Console.CursorVisible = false;
        foreach(char letter in word)
        {
            Console.Write(letter);
            Thread.Sleep(50);      
        }
        Thread.Sleep(200);
        Console.CursorVisible = true; 
    }
public void Run()
    {
        int choice = 0;
        while(choice != 6)
        {
            Console.Clear();
            Console.WriteLine("Monthly Budget");
            Console.WriteLine("1. Add Transaction");
            Console.WriteLine("2. View Transactions");
            Console.WriteLine("3. View Budget Report");
            Console.WriteLine("4. Edit Monthly Budget");
            Console.WriteLine("5. Save Budget");
            Console.WriteLine("6. Load Budget");
            Console.Write("Select an option: ");
            choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1: 
                    AddTransaction();
                    SortByDate();
                    break;
                case 2: 
                    ViewTransactions transaction = new ViewTransactions(_transactions);
                    transaction.Run();
                    
                    break;
                case 3: 
                    // BudgetReport report = new BudgetReport(_transactions);
                    // report.DisplaySummary();
                    break;


                
            }
        }

    }
}