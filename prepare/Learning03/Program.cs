using System;

class Program
{
    static void Main(string[] args)
    {   
        Fraction f0 = new Fraction(3);
        Fraction f1 = new Fraction(3, 4);
        Fraction f2 = new Fraction();
        Random randomNumber = new Random();

        Console.WriteLine(f0.GetFraction());
        Console.WriteLine(f0.GetDecimal());
        Console.WriteLine(f1.GetDecimal());
        Console.WriteLine(f1.GetFraction());

        for (int i=1; i <= 20; i++)
        {

            int upper = randomNumber.Next(1,11);
            int lower = randomNumber.Next(1,11);
            f2.SetUpper(upper);
            f2.SetLower(lower);


            Console.WriteLine($"Fraction {i}: string: {f2.GetFraction()} decimal: {f2.GetDecimal()}");
            
        }



    }
}