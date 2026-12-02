namespace ForRectangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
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
        }
    }
}
