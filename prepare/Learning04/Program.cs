using System;

class Program
{
    static void Main(string[] args)


    {   
        Assignment A1 = new Assignment("Alfred Hitchcock", "Math");
        Console.WriteLine(A1.GetSummary());

        MathAssignment MA1 = new MathAssignment("John Conner", "Geometry", "1.1", "1-5");
        Console.WriteLine(MA1.GetSummary());
        Console.WriteLine(MA1.GetHomeworkList());

        WritingAssignment WA1 = new WritingAssignment("Alvin Chipmunk", "Creative Writing 101", "The Lego, The Quidditch, and the Wario");
        Console.WriteLine(WA1.GetSummary());
        Console.WriteLine(WA1.GetWritingInformation());



    }
}