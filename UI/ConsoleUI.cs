using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Fitness_Tracker.UI
{
    internal class ConsoleUI
    {
        public static void DisplayMenu() // User menu options
        {
            Console.WriteLine("\nEnter your choice:");
            Console.WriteLine("1. Update your profile.");
            Console.WriteLine("2. Log a new workout.");
            Console.WriteLine("3. View your progress.");
            Console.WriteLine("4. Save data.");
            Console.WriteLine("5. Exit.");
            Console.WriteLine("*************************************************");
            Console.Write("Choice: ");
        }
    }
}
