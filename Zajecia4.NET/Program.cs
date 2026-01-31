using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = GetOutputPath(args);
            double piEstimate = CalculatePi();
            SaveResult(outputPath, piEstimate);
            DisplayResult(piEstimate, outputPath);
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine($"Error during file operation: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    static string GetOutputPath(string[] args)
    {
        return args.Length > 0 ? args[0] : "wynik_pi.txt";
    }

    static double CalculatePi()
    {
        const int numberOfPoints = 1_000_000;
        Random random = new Random();
        int pointsInsideCircle = 0;

        for (int i = 0; i < numberOfPoints; i++)
        {
            double x = random.NextDouble();
            double y = random.NextDouble();
            double distanceFromOrigin = Math.Sqrt(x * x + y * y);

            if (distanceFromOrigin <= 1.0)
            {
                pointsInsideCircle++;
            }
        }

        return 4.0 * pointsInsideCircle / numberOfPoints;
    }

    static void SaveResult(string filePath, double piEstimate)
    {
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            writer.WriteLine($"Estimated value of PI: {piEstimate:F10}");
            writer.WriteLine($"Actual value of PI: {Math.PI:F10}");
            writer.WriteLine($"Difference: {Math.Abs(piEstimate - Math.PI):F10}");
        }
    }

    static void DisplayResult(double piEstimate, string filePath)
    {
        Console.WriteLine("Monte Carlo PI Calculation Results:");
        Console.WriteLine("==================================");
        Console.WriteLine($"Estimated PI: {piEstimate:F10}");
        Console.WriteLine($"Actual PI:    {Math.PI:F10}");
        Console.WriteLine($"Difference:   {Math.Abs(piEstimate - Math.PI):F10}");
        Console.WriteLine($"\nResults saved to: {Path.GetFullPath(filePath)}");
    }
}
