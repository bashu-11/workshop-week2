using System;

namespace CircleApp
{
    class Circle
    {
        // Declare a constant variable
        public const double PI = 3.14;

        // Optional: methods to calculate area and perimeter
        public double CalculateArea(double radius)
        {
            return PI * radius * radius;
        }

        public double CalculatePerimeter(double radius)
        {
            return 2 * PI * radius;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Trying to modify constant value
            // Circle.PI = 3.14159; // ❌ This line will cause a compilation error

            // Uncommenting the above line will show:
            // "The left-hand side of an assignment must be a variable, property or indexer"

            // Demonstration of methods
            Circle c = new Circle();
            double radius = 6;

            Console.WriteLine($"For radius = {radius}");
            Console.WriteLine($"Area = {c.CalculateArea(radius)}");
            Console.WriteLine($"Perimeter = {c.CalculatePerimeter(radius)}");
        }
    }
}