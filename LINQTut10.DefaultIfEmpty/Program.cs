using LINQTut10.Shared;

namespace LINQTut10.DefaultIfEmpty
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var questions = Enumerable.Empty<Question>();

            // Overload 1
            var questions2 = questions.DefaultIfEmpty();

            foreach (var item in questions2)
            {
                Console.WriteLine(item);
            }

            // Overload 2
            var questions3 = questions.DefaultIfEmpty(Question.Default);

            foreach (var item in questions3)
            {
                Console.WriteLine(item);
            }

            Console.ReadKey();
        }
    }
}
