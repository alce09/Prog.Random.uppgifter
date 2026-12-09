using System;
using System.Collections.Generic;

namespace Uppgift4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random slump = new Random();

            
            List<int> nummer = new List<int>();

            Console.Write("Hur många lotter ska dras? ");
            int antal = int.Parse(Console.ReadLine());

            while (nummer.Count < antal)
            {
                int nyttnummer = slump.Next(1, 1001);

                if (!nummer.Contains(nyttnummer)) 
                {
                    nummer.Add(nyttnummer);
                    Console.WriteLine(nyttnummer);
                }

            }

            
        }
    }
}
