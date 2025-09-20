using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Fitness_Tracker.Models
{
    internal class Exercise 
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public double CaloriesBurnedPerMin { get; set; }
        public string Level { get; set; }
       
        // This method calculates the total calories burned
        // based on the exercise type and difficulty level
        public double CalculateCalories(double Duration)
        {
            // First, validate the input to make sure it's not negative or zero
            if (CaloriesBurnedPerMin <= 0 || Duration <= 0)
            {
                // throw an exception if the input is invalid
                throw new Exception("Calories burned per minute and duration must be a positive value."); 
            }

            // A variable to hold the calories factor based on the exercise type
            double typeFactor;
            switch (Type)
            {
                case "Cardio":
                    typeFactor = 2.7;
                    break;
                case "Strength":
                    typeFactor = 1.7;
                    break;
                case "Yoga":
                    typeFactor = 1.0;
                    break;
                default:
                    typeFactor = 1.0;
                    break;
            }
            // A variable to hold the calories factor based on the difficulty level
            double levelFactor;
            switch (Level)
            {
                case "Easy":
                    levelFactor = 1.0;
                    break;
                case "Medium":
                    levelFactor = 1.2;
                    break;
                case "Hard":
                    levelFactor = 1.5;
                    break;
                case "Extreme":
                    levelFactor = 2.0;
                    break;
                default:
                    levelFactor= 1.0;
                    break;
            }

            // Return the result calculate the total calories burned using both factor
            return CaloriesBurnedPerMin * Duration * typeFactor * levelFactor;
        }
    }
}
