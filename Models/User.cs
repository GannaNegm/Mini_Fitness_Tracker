using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mini_Fitness_Tracker.Models;

namespace Mini_Fitness_Tracker.Models
{
    internal class User
    {
        ///date of user...
        public String Name { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        public double Height { get; set; }
        public List<WorkoutPlan> Workoutplans { get; set; }

        public User() 
        {
            Workoutplans = new List<WorkoutPlan>();
        }

        // Method to update the old data...
        public void UpdateProfile(string name, int age, double weight, double height)
        {
            Name = name;
            Age = age;
            Weight = weight;
            Height = height;
        }

        // method to display data of user...
        public void ViewProfile()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Weight: {Weight},Hight: {Height}");
        }
    }
}

