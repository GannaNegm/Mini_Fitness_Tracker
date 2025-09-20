using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Fitness_Tracker.Models
{
    internal class ProgressTracker
    {
        // Daily stat properities
        public DateTime CurrentDay { get; set; }
        public double DailyCalories { get; set; }
        public double DailyMinutes { get; set; }

        // weekly stats properities
        public DateTime WeekStart { get; set; }
        public DateTime WeekEnd { get; set; }
        public double WeeklyCalories { get; set; }
        public double WeeklyMinutes { get; set; }
        public int ActiveDays { get; set; }
        public double AvgCaloriesPerActiveDay { get; set; }



        public void DisplayDailyStats(WorkoutPlan plan)
        {
            if (plan == null || plan.Exercises.Count == 0)
            {
                Console.WriteLine("There is no Exercises for today to display.");
                Console.WriteLine("Keep moving, tomorrow is a new chance");
            }
            DailyCalories = plan.CalculateDailyCalories();
            DailyMinutes = plan.TotalDuration();

            CurrentDay = plan.Date.Date;

            Console.WriteLine($"\n The Daily Report for {CurrentDay.ToShortDateString()}:");
            Console.WriteLine($"- Total Calories: {DailyCalories} cal");
            Console.WriteLine($"- Total Minutes: {DailyMinutes} min");

            if (DailyCalories >= 500 || DailyMinutes >= 45)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Excellent work today! You smashed it!");
                Console.ResetColor();
            }
            else if (DailyCalories >= 200 || DailyMinutes >= 20)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Good effort! Keep this momentum going!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Every step counts! Tomorrow is a chance to do more!");
                Console.ResetColor();
            }


        }

        public void DisplayWeeklyStats(List<WorkoutPlan> plans)
        {
            // to set the first and the last day in the week 
            WeekEnd = DateTime.Now.Date;
            WeekStart = WeekEnd.AddDays(-6);

            WeeklyCalories = 0;
            WeeklyMinutes = 0;
            ActiveDays = 0;

            foreach (var plan in plans)
            {
                // to make sure that the day is in the range of the week 
                if (plan.Date.Date >= WeekStart && plan.Date.Date <= WeekEnd)
                {
                    double dailyCalories = plan.CalculateDailyCalories();
                    double dailyMinutes = plan.TotalDuration();


                    // to calculate the active days in the week 
                    if (dailyMinutes > 0) 
                    { 
                        ActiveDays++; 
                    }

                    WeeklyCalories += dailyCalories;
                    WeeklyMinutes += dailyMinutes;
                }
            }

            if (ActiveDays > 0)
                AvgCaloriesPerActiveDay = WeeklyCalories / ActiveDays;

            Console.WriteLine($"\n The Weekly Report from {WeekStart.ToShortDateString()} to {WeekEnd.ToShortDateString()}:");
            Console.WriteLine($"- Total Calories: {WeeklyCalories} cal");
            Console.WriteLine($"- Total Minutes: {WeeklyMinutes} min");
            Console.WriteLine($"- Active Days in the week: {ActiveDays}");
            Console.WriteLine($"- The Average calories per active days: {Math.Round(AvgCaloriesPerActiveDay, 1)} cal");

            if (ActiveDays >= 5)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Fantastic consistency! You owned this week!");
                Console.ResetColor();
            }
            else if (ActiveDays >= 3)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Solid effort this week! Try to add a bit more next week!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Every beginning is important! Next week is your chance to grow stronger!");
                Console.ResetColor();
            }
        }
    }
}
