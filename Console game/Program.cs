using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Console_game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            bool Hit = true;
            bool isalive = true;
            int Health = 50;
            int isdamaged = -10;
            int helpinghand = +2;
            isdamaged -= Health;
            int age = 41;
            string myname = "The Random Dude";

            
            Console.WriteLine(myname);
            Console.WriteLine(age);
            Console.WriteLine("Yo");
            Console.WriteLine("What Up My 'Duds'");
            Console.ReadKey();
            Console.Clear();
            Console.Write("Thanks For !SHIRMPING! Out Last Week");
            Console.ReadKey();
            Console.Clear();
            Console.Write("Bring Me That Cup When Yo See It");
            
        }
    }
}
