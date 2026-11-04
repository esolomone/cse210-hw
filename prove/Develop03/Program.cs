using System;

class Program
{
    static void Main(string[] args)
    {
        string loopStatus = "";
        Reference r1 = new Reference("Moroni", 10, 4, 5);
        Reference r2 = new Reference("2 Nephi", 2, 25);
        Reference r3 = new Reference("D&C", 76, 40, 41);

        string p1 = " And when ye shall receive these things, I would exhort you that ye would ask God, the Eternal Father, in the name of Christ, if these things are not true; and if ye shall ask with a sincere heart, with real intent, having faith in Christ, he will manifest the truth of it unto you, by the power of the Holy Ghost. And by the power of the Holy Ghost ye may know the truth of all things.";
        string p2 = " Adam fell that men might be; and men are, that they might have joy.";
        string p3 = " And this is the gospel, the glad tidings, which the voice out of the heavens bore record unto us. That he came into the world, even Jesus, to be crucified for the world, and to bear the sins of the world, and to sanctify the world, and to cleanse it from all unrighteousness;";
        
        Scripture s1 = new Scripture(r1, p1);
        Scripture s2 = new Scripture(r2, p2);
        Scripture s3 = new Scripture(r3, p3);
        
        Random random = new Random();
        int randomNumber = random.Next(1,4);
        Scripture randomScripture = s1;
        
        switch (randomNumber)
        {
            case 1: randomScripture = s1; break;
            case 2: randomScripture = s2; break;
            case 3: randomScripture = s3; break;
        }

        Console.WriteLine(randomScripture.GetScripture());
        Console.WriteLine();
        Console.Write("Press enter to hide random words or type 'quit' to end. ");
        loopStatus = Console.ReadLine(); 
        do
        {
            if (loopStatus != "quit")
            {
            Console.Clear();
            randomScripture.HideWords(4);
            Console.WriteLine(randomScripture.GetScripture());
            Console.WriteLine();
            Console.Write("Press enter to hide random words or type 'quit' to end. ");
            loopStatus = Console.ReadLine();  
            }         
        }
        while (loopStatus != "quit" && randomScripture.FullyHidden() == false);

    }
}


