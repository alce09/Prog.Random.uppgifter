using System;

namespace Uppgift2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random slump = new Random();

            string[] färger = { "Röd", "Blå", "Grön", "Gul", "Orange", "Rosa", "Brun", "Lila", "Svart", "Vit"};

            Console.WriteLine("Hur många färger vill du slumpa. Du får max välja 10");
            int antal = int.Parse(Console.ReadLine());

            for(int i = 0; i < antal; i++)
            {
                int nummer = slump.Next(0, 10);

                Console.WriteLine(färger[nummer]);
            }
        }
    }
}
