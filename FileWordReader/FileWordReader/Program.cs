using System;
using System.IO;

namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Yo vro, luuletust tahad kuulda v?");
            string input = Console.ReadLine();

            if (input == "yes")
            {
                HandleReadf();
            }
            else if (input == "jah")
            {
                HandleReadf();
            }
            else if (input == "nah")
            {
                Console.WriteLine("Mine koju ära vro!");
            }
            else if (input == "ei")
            {
                Console.WriteLine("Trust me vro, ma olen Shakespeare");
            }
            else
            {
                Console.WriteLine("nah vro");
            }
        }

        static void HandleReadf()
        {
            string line;

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    int count = 0;
                    while (sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();
                        count++;
                        Console.WriteLine($"{count} {line} {line.Length}");
                    }
                    sr.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Faili ei saa lugeda");
                Console.WriteLine(e.Message);
                throw;
            }
        }
    }
}