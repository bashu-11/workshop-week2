using System;

class Program
{
    static void Main(string[] args)
    {
        // Create a DateTime variable for birthdate
        DateTime birthDate = new DateTime(2000, 5, 15); // Replace with your birthdate

        // Create a DateTime variable for current date and time
        DateTime currentDate = DateTime.Now;

        // Calculate age using TimeSpan
        TimeSpan ageSpan = currentDate - birthDate;
        int ageInYears = (int)(ageSpan.TotalDays / 365); // approximate age in years

        // Print birthdate, current date, and age
        Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
        Console.WriteLine($"Current Date: {currentDate.ToShortDateString()}");
        Console.WriteLine($"Age: {ageInYears} years");

        // Add 10 days to birthdate
        DateTime newDate = birthDate.AddDays(10);
        Console.WriteLine($"Birthdate after adding 10 days: {newDate.ToShortDateString()}");
    }
}