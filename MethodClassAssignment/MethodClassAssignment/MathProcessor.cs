using System;
using System.Collections.Generic;
using System.Text;

namespace MethodClassAssignment
{
    // Define a custom class that contains our method
    public class MathProcessor
    {
        // A void method that takes two integers, performs a math operation on the first
        // and displays the second integer to the console.

        // Param name = "firstNumber" (The first integer to perform a math operation on.
        // Param name = "secondNumber" (The second integer to display.
        
        public void ProcessNumbers(int firstNumber, int secondNumber)
        {
            // Perform a math operation on the first number (example: multiply by 2)
            int result = firstNumber * 2;

            // Display the result of the math operation
            Console.WriteLine($"First number after operation: {result}");

            // Display the second number directly
            Console.WriteLine($"Second number: {secondNumber}");
        }
    }
}
