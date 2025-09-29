

using System;

class LeapYearChecker
{
    static void Main()
    {
        Console.WriteLine("Leap Year Checker\n");

        // Ask user for input
        Console.Write("Enter a year to check: ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int userYear))
        {
            Console.WriteLine(CheckLeapYear(userYear));
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid integer year.");
        }
    }

    static string CheckLeapYear(int year)
    {
        if (year < 0)
        {
            return $"Year {year} is not valid. Please enter a non-negative year.";
        }

        if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
        {
            return $"Year {year} is a leap year.";
        }
        else
        {
            return $"Year {year} is not a leap year.";
        }
    }
}
