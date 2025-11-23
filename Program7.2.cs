namespace Pract7._2
{
    public class Program
    {

        static void FindMinMax<T>(T[] array, out T min, out T max) where T : IComparable<T>
        {
            min = array[0];
            max = array[0];

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].CompareTo(min) < 0)
                    min = array[i];
                if (array[i].CompareTo(max) > 0)
                    max = array[i];
            }
        }


        static void Main(string[] args)
        {
            int[] IntArray = {1, 2, 7, 8, 45, 9, 93, 6, 0 };
            double[] DoubleArray = {8.2, 4.1, 4, 6.1, 6.7, 2 };

            FindMinMax(IntArray, out int Intmin, out int Intmax);
            FindMinMax(DoubleArray, out double Doublemin, out double Doublemax);

            Console.WriteLine($"For int: min = {Intmin}, max = {Intmax}.");
            Console.WriteLine($"For double: min = {Doublemin}, max = {Doublemax}.");

            Console.ReadKey();
        }
    }
}
