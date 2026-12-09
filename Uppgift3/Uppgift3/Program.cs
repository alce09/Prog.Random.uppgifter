using System;

namespace Uppgift3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random slump = new Random();

            Console.WriteLine("Hur många dagar?");
            int antal = int.Parse(Console.ReadLine());

            double summa = 0;

            for(int i = 1; i <= antal; i++)
            {
                int temperatur = slump.Next(-20, 41);

                Console.WriteLine("Dag: " + i + "= " + temperatur + "grader celsuis");

                summa = summa + temperatur;
            }

            Console.WriteLine("Medeltemperaturen under " + antal + " dagar är " + (summa / antal + "."));



        }
    }
}
