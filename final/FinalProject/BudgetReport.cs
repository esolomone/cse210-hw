using System;
using System.Collections.Generic;

public class BudgetReport
{
    private List<Transaction> _transactions;
    private BudgetConstraint _limits;

    public BudgetReport(List<Transaction> transactions, BudgetConstraint limits)
    {
        _transactions = transactions;
        _limits = limits;
    }

    public void DisplayReport()
    {
        decimal totalIncome = 0;
        decimal totalExpenses = 0;
        decimal netBalance = 0;

        foreach (Transaction entry in _transactions)
        {
            decimal signedAmount = entry.amountBalance();
            netBalance += signedAmount;

            if (signedAmount > 0)
            {
                totalIncome += signedAmount;
            }
            else
            {
                totalExpenses += Math.Abs(signedAmount);
            }
        }

        Console.Clear();
        Console.WriteLine("\n======================================================================");
        Console.WriteLine($"                         BUDGET REPORT ({_transactions.Count} Entries)");
        Console.WriteLine("======================================================================");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Total Income:    {totalIncome,12:C}");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Total Expenses:  {totalExpenses,12:C}");

        Console.ForegroundColor = netBalance >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"Net Balance:     {netBalance,12:C}");
        Console.ResetColor();

        Console.WriteLine("\n--- Category Budget Constraints --------------------------------------");
        _limits.DisplayAllStatuses(_transactions);

        Console.WriteLine("======================================================================\n");
        Console.WriteLine("Press 'enter' to continue");
        Console.ReadLine();
    }

}
