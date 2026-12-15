using System;
using System.Collections.Generic;

public class BudgetConstraint
{
    private Dictionary<string, decimal> _categoryLimits;

    // Constructor initializes your exact 6 preset categories at $0
    public BudgetConstraint()
    {
        _categoryLimits = new Dictionary<string, decimal>
        {
            { "Misc", 0m },
            { "Food/Household", 0m },
            { "Fuel/Car", 0m },
            { "Entertainment", 0m },
            { "Subscription", 0m },
            { "Monthly Bill", 0m }
        };
    }

    // Prompts you to set or update all 6 categories in a row
    public void EditAllLimits()
    {
        Console.Clear();
        Console.WriteLine("=== Set Monthly Budget Limits ===");
        Console.WriteLine("(Press Enter to keep current limit)\n");

        List<string> categories = new List<string>(_categoryLimits.Keys);

        foreach (string category in categories)
        {
            Console.Write($"{category,-16} (Current: {_categoryLimits[category]:C}): $");
            string input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input) && decimal.TryParse(input, out decimal newLimit))
            {
                _categoryLimits[category] = Math.Round(newLimit, 2);
            }
        }

        Console.WriteLine("\nAll budget limits updated!");
    }

    // Calculates total spent for one category
public decimal CalculateSpent(string category, List<Transaction> transactions)
    {
        decimal total = 0;

        foreach (Transaction entry in transactions)
        {
            if (entry.GetCategory().Equals(category, StringComparison.OrdinalIgnoreCase))
            {
                total += Math.Abs(entry.amountBalance());
            }
        }

        return total;
    }

    // Displays all 6 categories with spent vs. limit status
    public void DisplayAllStatuses(List<Transaction> transactions)
    {
        foreach (var pair in _categoryLimits)
        {
            string category = pair.Key;
            decimal limit = pair.Value;
            decimal spent = CalculateSpent(category, transactions);
            decimal remaining = limit - spent;

            if (limit == 0 && spent == 0)
            {
                Console.WriteLine($"{category,-16} | Spent: {spent,9:C} / {"No Limit",9} | -");
            }
            else if (remaining < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{category,-16} | Spent: {spent,9:C} / {limit,9:C} | OVER BUDGET by {Math.Abs(remaining):C}!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{category,-16} | Spent: {spent,9:C} / {limit,9:C} | Remaining: {remaining:C}");
                Console.ResetColor();
            }
        }
    }

    // Helper for saving/loading limits
    public Dictionary<string, decimal> GetLimits()
    {
        return _categoryLimits;
    }

    public void SetLimit(string category, decimal amount)
    {
        if (_categoryLimits.ContainsKey(category))
        {
            _categoryLimits[category] = amount;
        }
    }
}
