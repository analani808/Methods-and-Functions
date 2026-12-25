using System;

class Program
{
    static void Main()
    {
        // Local function to check if the score is within the valid range (0 to 100)
        bool IsValidScore(double score)
        {
            return score >= 0 && score <= 100;
        }

        // 1. Read three exam scores from the user
        Console.Write("Enter first score (0-100): ");
        double score1 = double.Parse(Console.ReadLine()!);

        Console.Write("Enter second score (0-100): ");
        double score2 = double.Parse(Console.ReadLine()!);

        Console.Write("Enter third score (0-100): ");
        double score3 = double.Parse(Console.ReadLine()!);

        // 2. Validate all three scores using the local function
        if (!IsValidScore(score1) || !IsValidScore(score2) || !IsValidScore(score3))
        {
            Console.WriteLine("Error: Scores must be between 0 and 100.");
            return;
        }

        // 3. Call methods to calculate average, grade, and pass status
        double average = CalculateAverage(score1, score2, score3);
        char grade = GetGrade(average);
        bool passed = IsPassed(average);

        // 4. Print the final results
        Console.WriteLine($"Average Score: {average:F2}");
        Console.WriteLine($"Grade: {grade}");
        Console.WriteLine($"Status: {(passed ? "Passed" : "Failed")}");
    }

    // Calculates the arithmetic average of three scores
    static double CalculateAverage(double s1, double s2, double s3)
    {
        return (s1 + s2 + s3) / 3.0;
    }

    // Returns a letter grade based on the average score
    static char GetGrade(double average)
    {
        if (average >= 91) return 'A';
        if (average >= 81) return 'B';
        if (average >= 71) return 'C';
        if (average >= 61) return 'D';
        if (average >= 51) return 'E';
        return 'F';
    }

    // Determines whether the student passed (51 or higher)
    static bool IsPassed(double average)
    {
        return average >= 51;
    }
}
