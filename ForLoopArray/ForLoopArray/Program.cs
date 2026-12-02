namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Massiiv, mis sisaldab igat üksikut tähte sõnast "Hello"
            string[] helloArray = { "H", "e", "l", "l", "o" };

            for (int i = 0; i < helloArray.Length; i++)
            {
                Console.WriteLine(helloArray[i]);
            }

            Console.WriteLine("--------------------------------------");
            // Foreach-tüüpi iteratsioon, mille tulemus on samasugune võrreldes ülemise For-iteratsiooniga.
            foreach (string letter in helloArray)
            {
                Console.WriteLine(letter);
            }
        }
    }
}
