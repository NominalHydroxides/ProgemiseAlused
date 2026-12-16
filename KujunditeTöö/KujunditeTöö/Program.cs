namespace KujunditeTöö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle();
        }

        static void Pyramid()
        {
            Console.Clear();
            Console.WriteLine("Püramiid");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("\n\n");
            Console.WriteLine("Sisesta külje pikkus (püramiid on võrdkülgne, seega ainult üks väärtus sobib): ");

            int a = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Sisesta kõrgus (ridade arv): ");

            string amountOfLines = Console.ReadLine();
            int height = int.Parse(amountOfLines);

            for (int i = 1; i <= height; i++)
            {
                for (int j = 1; j <= height - i; j++)
                {
                    Console.Write(" ");
                }

                for (int k = 1; k <= (2 * i - 1); k++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
            int perimeterOfPyramid = 3 * a;
            Console.WriteLine($"Ümbermõõt: {perimeterOfPyramid} ühikut -> P = 3a");
            int totalSurfaceAreaPyr = a * a + 2 * a * height;
            Console.WriteLine($"3D täispindala: {totalSurfaceAreaPyr} ühikut ruudus -> S = a * a + 2ah");
        }

        static void Rectangle()
        {
            Console.Clear();
            Console.WriteLine("Ristkülik");
            Console.WriteLine("-------------------------");
            Console.WriteLine("\n\n");
            Console.WriteLine("Sisesta kahe külje mõõdud");
            Console.WriteLine("Pikkus: ");
            string length = Console.ReadLine();
            double lengthParsed = double.Parse(length);
            Console.WriteLine("Laius: ");
            string width = Console.ReadLine();
            double widthParsed = double.Parse(width);

            for (int row = 1; row <= lengthParsed; row++)
            {
                for (int column = 1; column <= widthParsed; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }
            double perimeterOfRectangle = 2 * (lengthParsed + widthParsed);
            Console.WriteLine($"Ümbermõõt: {perimeterOfRectangle} ühikut -> P = 2 * (a+b)");
            double surfaceAreaOfRect = lengthParsed * widthParsed;
            Console.WriteLine($"Pindala: {surfaceAreaOfRect} ühikut ruudus -> S = ab");
        }
    }
}
