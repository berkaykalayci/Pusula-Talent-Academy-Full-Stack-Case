using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class MaxIncreasingSubArraySolver
{
    public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
    {
        if (IsEmptyOrNull(numbers))
        {
            return SerializeEmptyResult();
        }

        var (bestSubarray, _) = FindMaxIncreasingSubarray(numbers);
        return JsonSerializer.Serialize(bestSubarray);
    }

    private static bool IsEmptyOrNull(List<int> numbers)
    {
        return numbers == null || numbers.Count == 0;
    }

    private static string SerializeEmptyResult()
    {
        return JsonSerializer.Serialize(new List<int>());
    }

    private static (List<int> bestSubarray, int bestSum) FindMaxIncreasingSubarray(List<int> numbers)
    {
        var bestSubarray = new List<int>();
        var currentSubarray = new List<int> { numbers[0] };
        
        int bestSum = numbers[0];
        int currentSum = numbers[0];

        for (int i = 1; i < numbers.Count; i++)
        {
            if (IsIncreasing(numbers[i], numbers[i - 1]))
            {
                AddToCurrentSubarray(currentSubarray, numbers[i], ref currentSum);
            }
            else
            {
                UpdateBestSubarrayIfNeeded(currentSubarray, currentSum, ref bestSubarray, ref bestSum);
                StartNewSubarray(currentSubarray, numbers[i], ref currentSum);
            }
        }

        UpdateBestSubarrayIfNeeded(currentSubarray, currentSum, ref bestSubarray, ref bestSum);
        return (bestSubarray, bestSum);
    }

    private static bool IsIncreasing(int current, int previous)
    {
        return current > previous;
    }

    private static void AddToCurrentSubarray(List<int> currentSubarray, int number, ref int currentSum)
    {
        currentSubarray.Add(number);
        currentSum += number;
    }

    private static void UpdateBestSubarrayIfNeeded(List<int> currentSubarray, int currentSum, 
        ref List<int> bestSubarray, ref int bestSum)
    {
        if (currentSum > bestSum)
        {
            bestSum = currentSum;
            bestSubarray = new List<int>(currentSubarray);
        }
    }

    private static void StartNewSubarray(List<int> currentSubarray, int number, ref int currentSum)
    {
        currentSubarray.Clear();
        currentSubarray.Add(number);
        currentSum = number;
    }
}
