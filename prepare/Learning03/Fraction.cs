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
        if (lower == 0)
        {
            lower = 1;
        }
        else
        {
            _lower = lower;
        }
    }
public double GetLower()
    {
        return _lower;
    }
public double GetUpper()
    {
        return _upper;
    }
public string GetFraction()
    {
        string fraction = ($"{GetUpper()}/{GetLower()}");
        return fraction;
    }
public double GetDecimal()
    {
        double dec = (double)_upper/_lower;
        return dec;
    }
}

