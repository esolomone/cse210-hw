public class Income : Transaction
{
   public Income(string date, string category, string name, decimal amount, string description) : base(date, category, name, amount, description)
    {
        
    }
    public override decimal amountBalance(decimal _amount)
    {
        decimal newAmount = _amount;
        return newAmount;
    }

}