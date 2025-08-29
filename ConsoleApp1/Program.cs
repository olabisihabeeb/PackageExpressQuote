// Author: Olabisi (Bisola Hassan)
// Course: [Your course/section]
// Assignment: Package Express Quote (Console App)
// Date: [Today’s date]
// Description: Prompts for package weight/dimensions, validates constraints, and prints shipping quote.

using System;                     // Provides Console
using System.Globalization;       // Allows safe number parsing

class Program
{
    static void Main()
    {
        // (1) First line must match assignment exactly
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // (2) Ask for package weight
        decimal weight = PromptForPositiveDecimal("Please enter the package weight:");

        // (3) If weight > 50 → stop program
        if (weight > 50)
        {
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;
        }

        // (4–6) Ask for width, height, length
        decimal width = PromptForPositiveDecimal("Please enter the package width:");
        decimal height = PromptForPositiveDecimal("Please enter the package height:");
        decimal length = PromptForPositiveDecimal("Please enter the package length:");

        // (7) If dimensions total > 50 → stop program
        decimal dimensionTotal = width + height + length;
        if (dimensionTotal > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // (8–9) Calculate quote
        decimal quote = (height * width * length * weight) / 100m;

        // (10) Display quote as $ with 2 decimals
        Console.WriteLine($"Your estimated total for shipping this package is: ${quote:0.00}");
        Console.WriteLine("Thank you!");
    }

    // Helper method → keeps asking until user enters a valid number
    static decimal PromptForPositiveDecimal(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? input = Console.ReadLine();

            if (decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value)
                || decimal.TryParse(input, out value))
            {
                if (value >= 0) return value;
            }

            Console.WriteLine("Please enter a valid non-negative number.");
        }
    }
}

