namespace FileCreate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("kirjutab faili");

            string filePath = "C:/Users/opilane/Desktop/WriteToFile.txt";
            string input = Console.ReadLine();

            File.WriteAllText(filePath, input);
        }
    }
}
