using System;

class Program
{
    static void Main()
    {
        // Local function to check if the number is positive
        bool IsPositive(int num)
        {
            return num > 0;
        }

        // 1. Read an integer from the user
        Console.Write("Enter an integer: ");
        int number = int.Parse(Console.ReadLine()!);

        // 2. Analyze the number and print each result on a separate line
        Console.WriteLine($"Positive: {(IsPositive(number) ? "Yes" : "No")}");
        Console.WriteLine($"Even or Odd: {(IsEven(number) ? "Even" : "Odd")}");
        Console.WriteLine($"Prime: {(IsPrime(number) ? "Yes" : "No")}");
        Console.WriteLine($"Digit Count: {CountDigits(number)}");
        Console.WriteLine($"Reversed Number: {ReverseNumber(number)}");
    }

    // Checks if a number is even
    static bool IsEven(int num)
    {
        return num % 2 == 0;
    }

    // Checks if a number is prime
    static bool IsPrime(int num)
    {
        if (num <= 1) return false;

        for (int i = 2; i <= Math.Sqrt(num); i++)
        {
            if (num % i == 0)
            {
                return false;
            }
        }
        return true;
    }

    // Counts how many digits the number consists of
    static int CountDigits(int num)
    {
        if (num == 0) return 1;

        int temp = Math.Abs(num);
        int count = 0;

        while (temp > 0)
        {
            temp /= 10;
            count++;
        }
        return count;
    }

    // Reverses the digits of the number (handles 0 and negative numbers)
    static int ReverseNumber(int num)
    {
        if (num == 0) return 0;

        int sign = num < 0 ? -1 : 1;
        int temp = Math.Abs(num);
        int reversed = 0;

        while (temp > 0)
        {
            int digit = temp % 10;
            reversed = reversed * 10 + digit;
            temp /= 10;
        }
        return reversed * sign;
    }
}
