using System;
using System.Collections.Generic;
using System.Linq;


public class SNumberCalculator
{
    public static void Main()
    {
        long N = 1000000000000L;
        long result = T(N);
        Console.WriteLine($"T(10^12) = {result}");
    }

    public static long T(long N)
    {
        long sum = 0;
        long maxSquareRoot = (long)Math.Sqrt(N);

        for (long root = 4; root <= maxSquareRoot; root++)
        {
            long square = root * root;
            if (IsSNumber(square, root))
            {
                sum += square;
            }
        }

        return sum;
    }

    private static bool IsSNumber(long n, long targetSum)
    {
        string digits = n.ToString();
        return CanSplit(digits, 0, 0, targetSum, 0);
    }

    private static bool CanSplit(string digits, int startIndex, long currentSum, long targetSum, int depth)
    {
        if (startIndex == digits.Length)
        {
            return currentSum == targetSum && depth >= 2;
        }

        for (int endIndex = startIndex + 1; endIndex <= digits.Length; endIndex++)
        {
            string partStr = digits.Substring(startIndex, endIndex - startIndex);

            if (partStr.Length > 1 && partStr[0] == '0')
            {
                continue;
            }

            long part = long.Parse(partStr);

            if (currentSum + part > targetSum)
            {
                break;
            }

            if (CanSplit(digits, endIndex, currentSum + part, targetSum, depth + 1))
            {
                return true;
            }
        }

        return false;
    }
}