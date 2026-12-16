namespace KujunditeTöö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vali kumbki neist neljast");
            Console.WriteLine("1. Püramiid");
            Console.WriteLine("2. Ristkülik");
            Console.WriteLine("3. Ruut");
            Console.WriteLine("4. Trapets");

            Console.WriteLine("Sisesta oma valik: ");
            int input = int.Parse(Console.ReadLine()!);

            if (input == 1)
            {
                Pyramid();
            }
            else if (input == 2)
            {
                Rectangle();
            }
            else if (input == 3)
            {
                Square();
            }
            else if (input == 4)
            {
                Trapezoid();
            }
            else
            {
                Console.WriteLine("Sellist valikut pole.");
            }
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

        static void Square()
        {
            Console.Clear();
            Console.WriteLine("Ruut");
            Console.WriteLine("-------------------------");
            Console.WriteLine("\n\n");
            Console.WriteLine("Sisesta ruudu külje pikkus: ");
            string length = Console.ReadLine();
            double lengthParsed = double.Parse(length);

            double widthParsed = lengthParsed;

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
            double perimeterOfSquare = 4 * lengthParsed;
            Console.WriteLine($"Ümbermõõt: {perimeterOfSquare} ühikut -> P = 4a");
            double surfaceAreaOfSqr = Math.Pow(lengthParsed, 2);
            Console.WriteLine($"Pindala: {surfaceAreaOfSqr} ühikut ruudus -> S = a * a");
        }

        static void Trapezoid()
        {
            Console.Clear();
            Console.WriteLine("Trapets");
            Console.WriteLine("-------------------------");
            Console.WriteLine("\n\n");
            Console.WriteLine("Sisesta mõõdud");
            Console.WriteLine("Aluse a pikkus: ");
            double sideA = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Aluse b pikkus: ");
            double sideB = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Haara c pikkus: ");
            double sideC = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Haara d pikkus: ");
            double sideD = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Kõrgus: ");
            double heightOfTr = double.Parse(Console.ReadLine()!);

            Console.WriteLine();
            double perimeterOfTr = sideA + sideB + sideC + sideD;
            Console.WriteLine($"Ümbermõõt: {perimeterOfTr} ühikut -> P = a+b+c+d");
            double surfaceAreaOfTr = ((sideA + sideB) * heightOfTr) / 2;
            Console.WriteLine($"Pindala: {surfaceAreaOfTr} ühikut ruudus -> S = ((a+b) * h) / 2");
        }
    }
}
