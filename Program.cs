// See https://aka.ms/new-console-template for more information
using Mini_Fitness_Tracker.Models;
using Mini_Fitness_Tracker.Engine;
using System;

namespace Mini_Fitness_Tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a new user 
            FitnessAppEngine appEngine = new FitnessAppEngine();

            // First interface
            Console.WriteLine("\n   Welcome to the Mini Fitness Tracker!");
            Console.WriteLine("******************************************");

            Console.WriteLine("\nPlease enter your data to start:"); // Take User's info
            Console.Write("Name: ");
            string userName = Console.ReadLine();
            while (userName.Any(char.IsDigit) || string.IsNullOrWhiteSpace(userName))
            {
                Console.WriteLine("Invalid. Name cannot contain numbers or be empty.");
                Console.Write("Name: ");
                userName = Console.ReadLine();
            }

            Console.Write("Age: ");
            int userAge;
            while (!int.TryParse(Console.ReadLine(), out userAge)) // Continuously take age as long as it is not number
            {
                Console.WriteLine("Invalid input. Please enter a valid number for age.");
                Console.Write("Age: ");
            }

            Console.Write("Weight (kg): ");
            double userWeight;
            while (!double.TryParse(Console.ReadLine(), out userWeight)) // Continuously take age as long as it is not number or decimal too
            {
                Console.WriteLine("Invalid input. Please enter a valid number for weight.");
                Console.Write("Weight (kg): ");
            }

            Console.Write("Height (cm): ");
            double userHeight;
            while (!double.TryParse(Console.ReadLine(), out userHeight)) // Continuously take age as long as it is not number or decimal 
            {
                Console.WriteLine("Invalid input. Please enter a valid number for height.");
                Console.Write("Height (cm): ");
            }

            User currentUser = new User();
            currentUser.UpdateProfile(userName, userAge, userWeight, userHeight);
            appEngine.CurrentUser = currentUser;

            Console.Clear(); // Clears Console Screeeen
            while (true)
            {
                appEngine.ShowMenu(); // Displays main menu
            }
        }
    }
}