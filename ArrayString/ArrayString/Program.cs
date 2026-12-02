namespace ArrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple!");

            // Näide 1
            var cities = Tuple.Create("Tallinn", "Pariis", "Rooma", "London", "Helsingi");
            // Massiiv ehk Array on muutuja, kus on mitu väärtust sees.

            // Tuple all on viis erinevat väärtust ja sellepärast saab antud
            // juhul 5 eset sisestada.
            Console.WriteLine("Euroopa linn: " + cities.Item4);
            Console.WriteLine("-----------------------------");

            // Näide 2
            string[] city = { "Tallinn", "Pariis", "Rooma", "London", "Helsingi" };

            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine(city[i]);
            }
            // For loopi abil kuvatakse kõik muutuja city väärtused konsooli.
            // Kui lisan [], siis see tähendab, et muutuja on massiiv.
            Console.WriteLine("-----------------------------");

            // Näide 3
            Console.WriteLine("Euroopa linn: " + city[3]);
            Console.WriteLine("-----------------------------");

            // Näide 4
            Random rnd = new Random();

            for (int i = city.Length - 1; i > 0; i--)
            {
                int randomIndex = rnd.Next(i + 1);

                string temp = city[i];
                city[i] = city[randomIndex];
                city[randomIndex] = temp;
            }

            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine(city[i]);
            }
        }
    }
}
