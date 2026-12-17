namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Aadu";
            int age = 67;

            // Create an instance of the Program class
            Program p = new Program();

            // Call the non-static methods using the object 'p'
            p.Intro(name, age);
            Console.WriteLine(p.NameAge(name, age));

            Console.WriteLine("Sisesta esimene number: ");
            int nr1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Sisesta teine number: ");
            int nr2 = int.Parse(Console.ReadLine());

            // Calling the Adding data method through 'p'
            int sum = p.Adding(nr1, nr2);
            Console.WriteLine($"Summa on: {sum}");
        }

        public void Intro(string name, int age)
        {
            Console.WriteLine($"Tere, minu nimi on {name} ja ma olen {age} aastat vana.");
        }

        public string NameAge(string name, int age)
        {
            return $"Tere, minu nimi on {name} ja ma olen {age} aastat vana.";
        }

        // Data method: returns an int instead of void
        public int Adding(int nr1, int nr2)
        {
            return nr1 + nr2;
        }
    }
}