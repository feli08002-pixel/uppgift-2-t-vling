using System;

namespace uppgift_2_Tävling
{
    class Program
    {
        static void Main()
        {
            Random slump = new Random();

            Console.Write("Hur många spelare? ");
            int spelare = int.Parse(Console.ReadLine());

            int högst = -1;
            int vinnare = 0;

            for (int i = 1; i <= spelare; i++)
            {
                int poäng = slump.Next(0, 101);
                Console.WriteLine("Spelare " + i + ": " + poäng);

                if (poäng > högst)
                {
                    högst = poäng;
                    vinnare = i;
                }
            }

            Console.WriteLine("Vinnare: Spelare " + vinnare);
        }
    }
}