namespace Pract7._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GenericList<Plant7> plants = new GenericList<Plant7>();

            plants.AddHead(new Plant7("Rose", 0.5));
            plants.AddHead(new Plant7("Tulip", 0.3));
            plants.AddHead(new Plant7("Oak", 3.0));
            plants.AddHead(new Plant7("Maple", 2.5));

            Console.WriteLine("List of plants:");
            foreach (Plant7 p in plants)
            {
                Console.WriteLine($"{p.Name} – height: {p.Height} m");
            }

            Console.WriteLine();
            Console.Write("Enter plant name to search: ");
            string search = Console.ReadLine();

            Plant7 found = plants.FindFirstOccurrence(search);

            if (found != null)
            {
                Console.WriteLine($"Found: {found.Name}, height: {found.Height} m");
            }
            else
            {
                Console.WriteLine("Plant not found.");
            }

            Console.ReadKey();
        }
    }
}
