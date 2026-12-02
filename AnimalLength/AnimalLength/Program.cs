namespace AnimalLength
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Massiivi (Array) tegemine
            string[] animals = { "Koer", "Kass", "Jänes", "Sipelgasiil", "Lendorav" };

            // 2. Programm peab aru saama sõna pikkusest
            string longestAnimal = "";
            int maxLength = 0;

            // 3. For loop tuleb teha, et saaks nimede pikkust omavahel võrrelda
            // for loopi sees tuleks kasutada If tingimuslauset.
            for (int i = 0; i < animals.Length; i++)
            {
                int currentLength = GetNameLength(animals[i]);
                Console.WriteLine($"{animals[i]} - {currentLength}");

                if (currentLength > maxLength)
                {
                    maxLength = currentLength;
                    longestAnimal = animals[i];
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Kõige pikem loomanimi on: {longestAnimal}");
        }

        // 4. Teed meetodi
        static int GetNameLength(string animalName)
        {
            return animalName.Length;
        }
    }
}
