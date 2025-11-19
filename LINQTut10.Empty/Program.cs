using LINQTut10.Shared;

namespace LINQTut10.Empty
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var questions = new List<Question>(); // Empty List

            foreach (var q in questions)
            {
                Console.WriteLine(q);
            }

            var questions2 = Enumerable.Empty<Question>(); // Empty List

            foreach (var q in questions2)
            {
                Console.WriteLine(q);
            }

            Console.ReadKey();
        }
    }
}
