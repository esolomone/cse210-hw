public class Transaction
{
    protected string _date;
    protected string _category;
    protected string _name;
    protected decimal _amount;
    protected string _description;


   public Transaction(string date, string category, string name, decimal amount, string description)
    {

        _date = date;
        _category = category;
        _name = name;
        _amount = amount;
        _description = description;


    }
    public Transaction(string category)
    {
        _category = category;
        GetDetails();
    }
    public virtual void GetDetails()
    {   
        Console.Clear();
        DateTime date = DateTime.Today;
        _date = date.ToShortDateString();
        Console.Write("Transaction name: ");
        _name = Console.ReadLine();
        Console.Clear();
        Console.Write("Amount: $");
        _amount = decimal.Parse(Console.ReadLine());
        Console.Write("Description: ");
        _description = Console.ReadLine();
    }
    public virtual void Display()
    {
        Console.WriteLine($"{_date,-12} | {_category,-15} | {_name,-18} | {_amount,10:C} | {_description}");
    }

    public virtual decimal amountBalance()
    {
        decimal newAmount = -1 * _amount;
        return newAmount;
    }
    public string GetCategory()
    {
        return _category;
    }
    public string GetDate()
    {
        return _date;
    }
    public virtual string GetString()
    {
        return $"Transaction|{_date}|{_category}|{_name}|{_amount}|{_description}";
    }


}