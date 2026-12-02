namespace ForCircle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Circle");

            double radius;
            double density = 0.4;
            string symbol = "*";

            do
            {
                Console.WriteLine("Enter radius: ");
                if (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0)
                {
                    Console.WriteLine("Radius must be a positive integer.");
                }
            }
            while (radius <= 0);

            Console.WriteLine();
            double rIn = radius - density, rOut = radius + density;

            for (double y = radius; y >= -radius; --y)
            {
                for (double x = -radius; x < rOut; x += 0.5)
                {
                    double value = x * x + y * y;
                    if (value >= rIn * rIn && value <= rOut * rOut)
                    {
                        Console.Write(symbol);
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }

            double circumference = 2 * Math.PI * radius;
            double area = Math.PI * radius * radius;

            Console.WriteLine();
            Console.WriteLine($"Circumference: {circumference:F2}");
            Console.WriteLine($"Surface area: {area:F2}");
        }
    }
}