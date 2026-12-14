public class Income : Transaction
{
    public Income(string date, string category, string name, decimal amount, string description) : base(date, category, name, amount, description)
    {
        
    }
    public Income(string category):base("Income")
    {   
    }
    public override decimal amountBalance(decimal _amount)
    {
        decimal newAmount = _amount;
        return newAmount;
    }
    public override void Display()
    {
        Console.BackgroundColor = ConsoleColor.Green;
        Console.WriteLine($"{_date,-12} | {_category,-15} | {_name,-18} | {_amount,10:C} | {_description}");
        Console.ResetColor();
    }


}