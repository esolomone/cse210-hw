    
    public class ViewTransactions
{   private List<Transaction> _transactions;

    public ViewTransactions(List<Transaction> transactions)
    {
        _transactions = transactions;
    }
    public void DisplayAllTransactions()
    {

        foreach(Transaction entry in _transactions)
        {
            entry.Display();
        }

    }
    public void DisplayCategory(string category)
    {
        foreach (Transaction entry in _transactions)
        {
            if (entry.GetCategory() == category)
            {
                entry.Display();
            }
        }
    }
    public void Run()
    {
        Console.Clear();
        Console.WriteLine("View Transactions");
        Console.WriteLine("1. View All Transactions");
        Console.WriteLine("2. View by Category");
        Console.Write("Select an option: ");
        int option1 = int.Parse(Console.ReadLine());

        switch(option1)
        {
            case 1:
                Console.Clear();
                DisplayAllTransactions();
                Console.WriteLine("Press 'enter' to continue");
                Console.ReadLine();
                break;
            case 2:
                Console.Clear();
                Console.WriteLine("Select a category:");
                Console.WriteLine("1. Misc");
                Console.WriteLine("2. Food/Household");
                Console.WriteLine("3. Fuel/Car Maintenance");
                Console.WriteLine("4. Entertainment");
                Console.WriteLine("5. Subscription");
                Console.WriteLine("6. Fixed expense");
                int choice2 = int.Parse(Console.ReadLine());
                List<string> type = new List<string>();
                type = ["Misc", "Food/Household", "Fuel/Car Maintenance", "Entertainment", "Subcription", "Monthly Bill"];
                Console.Clear();
                DisplayCategory(type[choice2 -1]);
                Console.WriteLine("Press 'enter' to continue");
                Console.ReadLine();
                break;

        }
    }
}

    
