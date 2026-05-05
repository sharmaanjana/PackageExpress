// See https://aka.ms/new-console-template for more information
using System;
using System;

class Program
{
    static void Main()
    {
        // Display welcome message
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Ask user for package weight
        Console.WriteLine("Please enter the package weight:");
        int weight = Convert.ToInt32(Console.ReadLine());

        // Check if weight exceeds limit
        if (weight > 50)
        {
            // Display error message and end program
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;
        }

        // Ask for package width
        Console.WriteLine("Please enter the package width:");
        int width = Convert.ToInt32(Console.ReadLine());

        // Ask for package height
        Console.WriteLine("Please enter the package height:");
        int height = Convert.ToInt32(Console.ReadLine());

        // Ask for package length
        Console.WriteLine("Please enter the package length:");
        int length = Convert.ToInt32(Console.ReadLine());

        // Calculate total dimensions
        int dimensionsTotal = width + height + length;

        // Check if dimensions exceed limit
        if (dimensionsTotal > 50)
        {
            // Display error message and end program
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // Calculate shipping quote:
        // Multiply dimensions, then multiply by weight, then divide by 100
        decimal quote = (width * height * length * weight) / 100m;

        // Display result formatted as currency
        Console.WriteLine("Your estimated total for shipping this package is: $" + quote.ToString("0.00"));

        // Thank the user
        Console.WriteLine("Thank you!");

        // Prevent console from closing immediately
        Console.ReadLine();
    }
}