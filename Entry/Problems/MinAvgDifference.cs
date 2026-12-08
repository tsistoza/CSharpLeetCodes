using System;
using System.Collections.Generic;

namespace _2256
{
    public static class Globals
    {
        public static int[] nums = { 2, 5, 3, 9, 5, 3 };
    }
    public class Program
    {
        public int MinimumAverageDifference(int[] nums)
        {
            int n = nums.Length;
            if (n == 1) return 0;

            long sumLeft = 0, sumRight = 0;
            int numLeft = 0, numRight = 0;
            for (int i=0; i<n; i++)
            {
                sumRight += nums[i];
                numRight++;
            }

            // Find Miniumum
            int minAvgDiff = int.MaxValue, index = -1;
            for (int i=0; i<n; i++)
            {
                int currLeft = 0, currRight = 0;
                sumLeft += nums[i];
                sumRight -= nums[i];
                currLeft = (int)(sumLeft / (numLeft + 1));
                if (i < n-1) currRight = (int)(sumRight / (numRight - 1));
                int currAvgDiff = Math.Abs(currLeft - currRight);
                Console.WriteLine($"index = {i}, currAvgDiff = {currAvgDiff}, minAvgDiff = {minAvgDiff}");
                numLeft++;
                numRight--;

                if (minAvgDiff > currAvgDiff)
                {
                    index = i;
                    minAvgDiff = currAvgDiff;
                }
            }

            return index;
        }
    }
}
