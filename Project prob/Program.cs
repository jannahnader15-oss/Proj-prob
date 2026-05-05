
using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

        Array.Sort(data);

        Console.WriteLine("Sorted Data:");
        foreach (var num in data)
            Console.Write(num + " ");

        Console.WriteLine("\n");

        double mean = data.Average();

        double median = GetMedian(data);

        int mode = data.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .First().Key;

        int range = data.Max() - data.Min();

        double variance = data.Select(x => Math.Pow(x - mean, 2)).Average();

        double stdDev = Math.Sqrt(variance);

        double q1 = GetPercentile(data, 25);
        double q2 = GetPercentile(data, 50);
        double q3 = GetPercentile(data, 75);

        double p20 = GetPercentile(data, 20);
        double p50 = GetPercentile(data, 50);

        double iqr = q3 - q1;

        double sumDev = data.Select(x => x - mean).Sum();

        Console.WriteLine($"Mean = {mean}");
        Console.WriteLine($"Median = {median}");
        Console.WriteLine($"Mode = {mode}");
        Console.WriteLine($"Variance = {variance}");
        Console.WriteLine($"Standard Deviation = {stdDev}");
        Console.WriteLine($"Range = {range}");

        Console.WriteLine($"P20 = {p20}");
        Console.WriteLine($"P50 = {p50}");

        Console.WriteLine($"Q1 = {q1}");
        Console.WriteLine($"Q2 = {q2}");
        Console.WriteLine($"Q3 = {q3}");

        Console.WriteLine($"IQR = {iqr}");
        Console.WriteLine($"Sum of Deviations = {sumDev}");

        Console.WriteLine("\nCheck Outliers:");

        foreach (var num in data)
        {
            if (num < q1 - 1.5 * iqr || num > q3 + 1.5 * iqr)
                Console.WriteLine(num + " → Outlier");
            else
                Console.WriteLine(num + " → Not Outlier");
        }
        {
        }
    }

    static double GetMedian(int[] data)
    {
        int n = data.Length;
        if (n % 2 == 0)
            return (data[n / 2] + data[n / 2 - 1]) / 2.0;
        else
            return data[n / 2];
    }

    static double GetPercentile(int[] sortedData, double percentile)
    {
        double position = (percentile / 100.0) * (sortedData.Length + 1);

        int index = (int)position;

        if (index <= 0) return sortedData[0];
        if (index >= sortedData.Length) return sortedData[sortedData.Length - 1];

        double fraction = position - index;

        return sortedData[index - 1] + fraction * (sortedData[index] - sortedData[index - 1]);
    }
}