using System.Security.Cryptography.X509Certificates;

class Fraction
{
    private int _upper;
    private int _lower;

    public Fraction()
    {
        _upper = 1;
        _lower = 1;
    }
    public Fraction(int upper)
    {
           _upper = upper;
           _lower = 1; 
    }
    public Fraction(int upper, int lower)
    {
        _upper = upper;
        _lower = lower;
    }
public void SetUpper(int upper)
    {
        _upper = upper;
    }
public void SetLower(int lower)
    {
        if(lower != 0)
        {
            _lower = lower;
        }
        else
        {
            lower = 1;
        }
    }
public double GetLower()
    {
        return _lower;
    }
public double GetUpper()
    {
        return _;
    }
public string GetFraction()
    {
        string fraction = ($"{GetLower()}/{GetUpper()}");
        return fraction;
    }
public double GetDecimal()
    {
        double dec = _upper/_lower;
        return dec;
    }
}

