using System.Text;
using System.Text.RegularExpressions;
using System.Text.Encodings;

namespace FindWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta otsitav sõna");
            Console.WriteLine("Kasuta formaati: s--a, kus - tähistab tundmatut tähte");

            string input = Console.ReadLine();
            WordFinder(input);
        }

        private static void WordFinder(string choice)
        {
            Regex regularExpression = new Regex(@"\b" + choice.Replace("-", "\\w"),
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/lemmad.txt", Encoding.Default))
                {
                    int numberOfLine = 0;

                    while (sr.EndOfStream == false)
                    {
                        string line = sr.ReadLine();

                        if (line.Length == choice.Length)
                        {
                            MatchCollection matchCollection = regularExpression.Matches(line);

                            if (matchCollection.Count > 0)
                            {
                                numberOfLine++;
                                Console.WriteLine(numberOfLine + " " + line);
                            }
                        }
                    }
                    sr.Close();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
