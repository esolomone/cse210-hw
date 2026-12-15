public class Subscription : MonthlyBill
{
    private bool _autoRenew;
    public Subscription(string date, string category, string name, decimal amount, string description, string billDate, bool autoRenew) : base(date, category, name, amount, description, billDate)
    {
        _billDate = billDate;
        _autoRenew = autoRenew;
        _category = "Subscription";
    }
    public Subscription(string category):base(category)
    {
        _category = category;

    }

    public override void GetDetails()    
    {
        base.GetDetails();
        Console.Write("Auto Renew (Y/N): ");
        string answer = Console.ReadLine();
        if(answer == "y" || answer == "Y")
        {
            _autoRenew = true;
        }
        else if(answer == "n" || answer == "N")
        {
            _autoRenew = false;
        }
        else
        {
            Console.WriteLine($"Invalid entry, auto renew is {_autoRenew}");
        }

    }
    public override void Display()
    {
        Console.WriteLine($"{_date,-12} | {_category,-15} | {_name,-18} | {_amount,10:C} | {_description} (Bill: {_billDate}, Auto-Renew: {(_autoRenew ? "Yes" : "No")})");
    }
    public override string GetString()
    {
        return $"Subscription|{_date}|{_category}|{_name}|{_amount}|{_description}|{_billDate}|{_autoRenew}";
    }


}
