using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab_7
{
    internal class UserFitness
    {
        public string Name { get; }
        public int[] Steps { get; }
        public int[] Calories { get; }
        public int StepGoal { get; }
        public int CalorieGoal { get; }

        public UserFitness(string name, int[] steps, int[] calories, int stepGoal, int calorieGoal)
        {
            if (steps == null || calories == null)
                throw new ArgumentNullException("Steps and calories arrays cannot be null.");
            if (steps.Length != 7 || calories.Length != 7)
                throw new ArgumentException("Steps and calories arrays must have exactly 7 elements.");
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Steps = steps;
            Calories = calories;
            StepGoal = stepGoal;
            CalorieGoal = calorieGoal;
        }

        public (double avgSteps, double avgCalories) Average()
        {
            return (Steps.Average(), Calories.Average());
        }

        public (int day, int steps, int calories) BestDay()
        {
            int maxSteps = Steps.Max();
            int day = Array.IndexOf(Steps, maxSteps);
            return (day + 1, Steps[day], Calories[day]);
        }

        public bool OnTrack()
        {
            int daysMet = 0;
            for (int i = 0; i < 7; i++)
            {
                if (Steps[i] >= StepGoal && Calories[i] <= CalorieGoal)
                    daysMet++;
            }
            return daysMet >= 5;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var users = new List<UserFitness>
            {
                new UserFitness(
                    "Alice",
                    new int[] { 10000, 12000, 9000, 11000, 13000, 8000, 10500 },
                    new int[] { 2000, 2100, 1900, 1800, 2200, 1950, 2000 },
                    10000,
                    2000
                ),
                new UserFitness(
                    "Bob",
                    new int[] { 8000, 8500, 9000, 9500, 10000, 10500, 11000 },
                    new int[] { 2500, 2400, 2300, 2200, 2100, 2000, 1900 },
                    9000,
                    2200
                )
            };

            Console.Write("Enter user name: ");
            string inputName = Console.ReadLine();
            var user = users.FirstOrDefault(u => u.Name.Equals(inputName, StringComparison.OrdinalIgnoreCase));
            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            var (avgSteps, avgCalories) = user.Average();
            var (bestDay, bestSteps, bestCalories) = user.BestDay();
            bool onTrack = user.OnTrack();

            Console.WriteLine($"Weekly average steps: {avgSteps:F0}");
            Console.WriteLine($"Weekly average calories: {avgCalories:F0}");
            Console.WriteLine($"Best day: Day {bestDay} (Steps: {bestSteps}, Calories: {bestCalories})");
            Console.WriteLine($"On track: {(onTrack ? "Yes" : "No")}");
        }
    }
}
