using System;

namespace SomethingCool
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Meetodi kutsumine");

        StartHere:
            Console.WriteLine("Bro, 1 või 2?");

            try
            {
                int inputNumberParsed = int.Parse(Console.ReadLine()!);

                if (inputNumberParsed == 1)
                {
                    ForLoop();
                }
                else if (inputNumberParsed == 2)
                {
                    WhileLoop();
                }
                else
                {
                    Console.WriteLine("Nah, 1 või 2.");
                    goto StartHere;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Mis sul viga on? Mis osa lausest '1 või 2' jäi sulle arusaamatuks?");
                goto StartHere;
            }
            catch (OverflowException)
            {
                Console.WriteLine("MEES, MA ÜTLESIN 1 VÕI 2!");
                goto StartHere;
            }
        }

        static void ForLoop()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Tere tulemast floor oop");
            }
        }

        static void WhileLoop()
        {
            int j = 0;
            while (j < 3)
            {
                Console.WriteLine("Tere tulemast why oop");
                j++;
            }
        }
    }
}