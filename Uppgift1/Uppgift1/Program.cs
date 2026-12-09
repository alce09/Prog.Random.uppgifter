using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uppgift1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många spelare deltar?");
            int antal = int.Parse(Console.ReadLine());

            int[] poäng = new int[antal];

            int högsta = 0;
            int vinnare = 0;

            Random slump = new Random();
            for(int i = 1; i <= antal ; i++)
            {
                int nummer = slump.Next(1, 101);
                Console.WriteLine($"Spelare {i} fick nummer: {nummer}");

                if(nummer>högsta)
                {
                    
                    vinnare = i;
                }
            }

            Console.WriteLine("Högsta poängen fick spelare nummer: " + vinnare);

        }
    }
}
