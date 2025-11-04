using System;

internal class Task4
{
    private static void Main(string[]args)
    {
        // Declare and initialize variables
        byte myByte = 1;
        short myShort = 10;
        int myInt = 42;
        long myLong = 1000;
        float myFloat = 3.14f;
        double myDouble = 3.1415;
        decimal myDecimal = 10.5m;
        char myChar = 'A';
        bool myBool = true;

        // Type conversions
        string intToString = myInt.ToString();          // int -> string
        double stringToDouble = double.Parse("3.14");   // string -> double

        // Print variables with type labels
        Console.WriteLine("byte: " + myByte);
        Console.WriteLine("short: " + myShort);
        Console.WriteLine("int: " + myInt);
        Console.WriteLine("long: " + myLong);
        Console.WriteLine("float: " + myFloat);
        Console.WriteLine("double: " + myDouble);
        Console.WriteLine("decimal: " + myDecimal);
        Console.WriteLine("char: " + myChar);
        Console.WriteLine("bool: " + myBool);
        Console.WriteLine("Integer converted to string: " + intToString);
        Console.WriteLine("String \"3.14\" converted to double: " + stringToDouble);
    }
}