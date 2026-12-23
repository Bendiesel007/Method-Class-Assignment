using System;
using MethodClassAssignment;

public class Program
{
    public static void Main(string[] args)
    { 
        // Instatiate the MathProcessor class so we can call its methods
        MathProcessor processor = new MathProcessor();

        // Call the method using normal parameter passing
        processor.ProcessNumbers(5, 10); // First number = 5, second number = 10

        // Call the method using named parameters
        processor.ProcessNumbers(secondNumber: 20, firstNumber: 7); // First number = 7, second number = 20

        // Pause the console so the output remains visible until the user presses a key
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
