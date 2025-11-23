namespace Pract7._1
{
     public class Program
    {
            static void Swap<T>(ref T lhs, ref T rhs)
            {
                T temp;
                temp = lhs;
                lhs = rhs;
                rhs = temp;
            }

            static void Main(string[] args)
            {
                int a = 1;
                int b = 2;

                Swap<int>(ref a, ref b);

                Console.WriteLine($"a={a} b={b}");

                double c = 3.5;
                double d = 18.14;

                Swap<double>(ref c, ref d);

                Console.WriteLine($"c={c} d = {d}");

                string s0 = "Hello!";
                string s1 = "Bye!";

                Swap<string>(ref s0, ref s1);

                Console.WriteLine($"s0={s0} s1={s1}");

                Console.ReadKey();
            }
        
    }
}
