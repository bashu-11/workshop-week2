using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a List of favorite fruits
        List<string> fruits = new List<string> { "Apple", "Banana", "Mango" };

        // Add a new fruit
        fruits.Add("Orange");

        // Remove one fruit
        fruits.Remove("Banana");

        // Print all fruits using foreach
        Console.WriteLine("Fruits in the list:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        // Create a Dictionary with fruit IDs
        Dictionary<int, string> fruitDict = new Dictionary<int, string>
        {
            { 1, "Apple" },
            { 2, "Banana" },
            { 3, "Mango" }
        };

        // Add a new entry
        fruitDict.Add(4, "Orange");

        // Print all key-value pairs
        Console.WriteLine("\nFruits in the dictionary:");
        foreach (KeyValuePair<int, string> entry in fruitDict)
        {
            Console.WriteLine($"ID: {entry.Key}, Fruit: {entry.Value}");
        }
    }
}