using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text.Json;
using System.Threading.Tasks;
using Mini_Fitness_Tracker.Models;
using Mini_Fitness_Tracker.UI;
using System.IO;

namespace Mini_Fitness_Tracker.Engine
{
    internal class FitnessAppEngine
    {
        public List<User> Users { get; set; } = new List<User>(); // Users' List
        public User CurrentUser { get; set; }

        public void ShowMenu() // Method to call main menu 
        {
            ConsoleUI.DisplayMenu(); // Main menu options from UI class
            
            string input = Console.ReadLine(); // Reads user's choice
            Console.Clear(); // Clears the screen

                switch (input)
                {
                    case "1": // Updates user info
                        Console.Write("Enter your new name: ");
                        string newName = Console.ReadLine();
                        while (newName.Any(char.IsDigit) || string.IsNullOrWhiteSpace(newName))
                        {
                            Console.WriteLine("Invalid. Name cannot contain numbers or be empty.");
                            Console.Write("Name: ");
                            newName = Console.ReadLine();
                        }

                        Console.Write("Your new age: ");
                        int newAge;
                        while (!int.TryParse(Console.ReadLine(), out newAge)) // Continuously take  new age as long as it is not number
                        {
                            Console.WriteLine("Invalid input. Please enter a valid number for age.");
                            Console.Write("Your new age: ");
                        }

                        Console.Write("Your new weight (kg): ");
                        double newWeight;
                        while (!double.TryParse(Console.ReadLine(), out newWeight)) // Continuously take  new weight as long as it is not number
                        {
                            Console.WriteLine("Invalid input. Please enter a valid number for weight.");
                            Console.Write("Your new weiht (kg): ");
                        }

                        Console.Write("Your new height (cm): ");
                        double newHeight;
                        while (!double.TryParse(Console.ReadLine(), out newHeight)) // Continuously take  new height as long as it is not number
                        {
                            Console.WriteLine("Invalid input. Please enter a valid number for height.");
                            Console.Write("Your new height (cm): ");
                        }

                        CurrentUser.UpdateProfile(newName, newAge, newWeight, newHeight); // Sends the new updated data
                        Console.WriteLine("Profile updated successfully!");

                        break;
                    case "2":
                        LogWorkout(); // To enter a new workout 
                        break;
                    case "3":
                        ShowProgress();
                        break;
                    case "4":
                        SaveData();
                        break;
                    case "5":
                        Console.WriteLine("Goodbye! Wishing you good health and fitness.");
                        break;
                    default:
                        Console.WriteLine("Your choice is valid!");
                        break;
                }

        }

        public void LogWorkout() // Method for a new workout 
        {
            Console.Write("Enter exercise name: ");
            string name = Console.ReadLine();

            Console.Write("Its type(Cardio / Strength / Yoga): ");
            string type = Console.ReadLine();

            Console.Write("Its level(Easy / Medium / Hard / Extreme): ");
            string level = Console.ReadLine();

            Console.Write("Its calories burned per minut: ");
            double caloriesBurnedPerMin;
            while (!double.TryParse(Console.ReadLine(), out caloriesBurnedPerMin)) // Continuously take age as long as it is not number or decimal 
            {
                Console.WriteLine("Invalid , please enter a number of calories burned per minut");
                Console.Write("Enter its calories burned per minut: ");
            }

            Console.Write("Enter the exercise duration: ");
            double duration;
             // double.TryParse(Console.ReadLine(), out duration);
            while (!double.TryParse(Console.ReadLine(), out duration)) // Continuously take age as long as it is not number or decimal 
            {
                Console.WriteLine("Invalid , please enter a number of duration.");
                Console.Write("Enter the exercise duration: ");
            }

            Exercise exercise = new Exercise(); // Creates and saves the new exercise
            exercise.Name = name;
            exercise.Type = type;
            exercise.Level = level;
            exercise.CaloriesBurnedPerMin = caloriesBurnedPerMin;

            WorkoutPlan todayPlan = CurrentUser.Workoutplans.FirstOrDefault(p => p.Date == DateTime.Today); // 
            if (todayPlan == null)
            {
                WorkoutPlan newPlan = new WorkoutPlan();
                newPlan.AddExercise(exercise, duration);
                CurrentUser.Workoutplans.Add(newPlan);
            }
            else 
            {
                todayPlan.AddExercise(exercise, duration);
            }
        }

        public void ShowProgress()
        {
            ProgressTracker tracker = new ProgressTracker();
            WorkoutPlan todayPlan = CurrentUser.Workoutplans.FirstOrDefault(p => p.Date == DateTime.Today);
            if (todayPlan != null) 
            {
                tracker.DisplayDailyStats(todayPlan);
            }
            else
            {
                Console.WriteLine("There's no workout to this day.");
            }
            tracker.DisplayWeeklyStats(CurrentUser.Workoutplans);
        }
        public void SaveData()
        {
            string jsonData = JsonSerializer.Serialize(Users);
            File.WriteAllText("users.json", jsonData);
            Console.WriteLine("Data has been saved successfully.");
        }
    }
}
