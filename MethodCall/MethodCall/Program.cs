namespace MethodCall
{
    internal class Program
    {
        static void SayHello()
        {
            Console.WriteLine("Hello!");
        }

        static void SayGoodbye()
        {
            Console.WriteLine("Goodbye!");
        }

        static void Main(string[] args)
        {
            SayHello();
            Thread.Sleep(500);
            SayGoodbye();
        }
    }
}
