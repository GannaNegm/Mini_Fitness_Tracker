using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Fitness_Tracker.Models
{
    internal class WorkoutPlan // Anyday's Plan 
    {
        public DateTime Date { get; set; } = DateTime.Today;
        public List<Exercise> Exercises { get; set; } = new List<Exercise>(); // Exercises' list
        public Dictionary<string, double> DurationPerExercise { get; set; } = new Dictionary<string, double>(); // Save the exercise with its own duration time

        public void AddExercise(Exercise exercise, double duration) // Adds the exercise to the list 
        {

            Exercises.Add(exercise);
            DurationPerExercise[exercise.Name] = duration; // With its duration
        }

        public void RemoveExercise(string exercise) // Removes any exercise user wants 
        {
            var ex = Exercises.FirstOrDefault(e => e.Name == exercise); // Returns exercise's name or nul if not exist after loop inside the list
            if (ex != null)
            {
                Exercises.Remove(ex);
                DurationPerExercise.Remove(exercise);
            }
            else // Not found 
            {
                Console.WriteLine($"{exercise} deosn't exist in todays's list");
            }
        }

        public double CalculateDailyCalories() // Calculates total calories burned in a specofic day
        {
            double total = 0;
            foreach (var ex in Exercises)
            {
                double duration = DurationPerExercise[ex.Name];
                total += ex.CalculateCalories(duration);
            }
            return total;
        }

        public double TotalDuration() // Sums all time duration per exercise
        {
            return DurationPerExercise.Values.Sum();
        }
    }
}
