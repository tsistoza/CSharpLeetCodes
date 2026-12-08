// LeetCode 1800
using System;
using System.Collections.Generic;

namespace _1800
{
    public static class Globals
    {
        public static int[] nums = { 12, 17, 15, 13, 10, 11, 12 };
    }
    public class Program
    {
        public int MaxAscendingSum(int[] nums)
        {
            int n = nums.Length;
            int sum = 0, tempSum = 0;
            int start = 0, end = start + 1;
            while (start < n)
            {
                tempSum = nums[start];
                while (end < n)
                {
                    if (nums[end - 1] >= nums[end])
                    {
                        sum = Math.Max(sum, tempSum);
                        tempSum = nums[end];
                        start = end;
                    }
                    else tempSum += nums[end];
                    end++;
                }

                if (end == n) break;
            }

            return Math.Max(sum, tempSum);
        }
    }
}