using System;

class Program
{
    static void Main(string[] args)
    {
        Fraction f1 = new Fraction();
        Random randomNumber = new Random();
        for(int i=1; i <= 20; i++)
        {

            int upper = randomNumber.Next(1,11);
            int lower = randomNumber.Next(1,11);
            f1.SetUpper(upper);
            f1.SetLower(lower);


            Console.WriteLine($"Fraction {i}: string: {f1.GetFraction()} decimal: {f1.GetDecimal()}");
            
        }



    }
}