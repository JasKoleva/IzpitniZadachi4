using System;

namespace izpitniZadachi4
{
    class Program
    {
        static void Main(string[] args)
        {
            int br = int.Parse(Console.ReadLine());
            int m = 0;
            int g = 0; 
            int o = 0;
            for (int i = 1; i<=br; i++)
            {
                double gr = double.Parse(Console.ReadLine());
                if (gr >= 100 && gr < 200) m += 1;
                else if (gr < 300) g += 1;
                else if (gr < 400) o += 1;
            }
            Console.WriteLine($"Group 1: {m} craft-desserts.");
            Console.WriteLine($"Group 2: {g} craft-desserts.");
            Console.WriteLine($"Group 3: {o} craft-desserts.");
        }
    }
}
