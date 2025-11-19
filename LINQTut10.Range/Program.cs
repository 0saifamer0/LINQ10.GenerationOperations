namespace LINQTut10.Range
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Before LINQ (Imperative Code) → How to achive
            int[] range = new int[10];

            for (int i = 0; i < range.Length; i++)
            {
                range[i] = i + 1;
            }

            for (int i = 0; i < range.Length; i++)
            {
                Console.Write($"{range[i]} ");
            }

            Console.WriteLine();

            // After LINQ (Declarative Code) → What to achive
            var range2 = Enumerable.Range(1, 10);

            foreach (var number in range2)
            {
                Console.Write($"{number} ");
            }

            Console.ReadKey();
        }
    }
}
