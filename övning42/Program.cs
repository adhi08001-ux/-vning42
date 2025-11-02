using System;

namespace övning42
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = int.MinValue; 
            string b;

            do
            {
                Console.Write("Skriv in ett heltal: ");
                int c;

                while (!int.TryParse(Console.ReadLine(), out c))
                {
                    Console.Write("Ogiltig inmatning, försök igen: ");
                }

                if (c > a)
                {
                    a = c;
                }

                Console.Write("Vill du skriva in ett heltal till? (ja/nej): ");
                b = Console.ReadLine().ToLower();

            } while (b == "ja");

            Console.WriteLine($"\nDet största talet du skrev in var: {a}");
        }
    }
}