public class MonthlyBill : Transaction
{
    protected string _billDate;
    public MonthlyBill(string date, string category, string name, decimal amount, string description, string billDate) : base(date, category, name, amount, description)
    {
        _billDate = billDate;
        _category = category;
    }
    public MonthlyBill(string category):base(category)
    {
        _category = category;
    }

    public override void GetDetails()    
    {
        base.GetDetails();
        Console.Write("Charge date (MM/DD): ");
        _billDate = Console.ReadLine();
    }
    public override void Display()
    {
        Console.WriteLine($"{_date,-12} | {_category,-15} | {_name,-18} | {_amount,10:C} | {_description} (Bill: {_billDate})");
    }
    public override string GetString()
    {
        return $"MonthlyBill|{_date}|{_category}|{_name}|{_amount}|{_description}|{_billDate}";
    }


}
