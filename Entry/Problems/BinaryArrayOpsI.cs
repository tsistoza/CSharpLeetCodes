// LeetCode 3191
using System;
using System.Collections.Generic;

namespace _3191
{
    public static class Globals
    {
        public static int[] nums = { 1, 0, 0, 1, 1, 0, 1, 1, 1 };
    }
    public class Program
    {
        public int MinOperations(int[] nums)
        {
            int operations = 0;
            int sum = 0, currSum = 0;
            int n = nums.Length;

            int start = 0, end = 0;
            while (end - start < 3)
            {
                currSum += nums[end];
                end++;
            }

            end--;
            while (end < n)
            {
                if (start > 0)
                {
                    currSum -= nums[start-1];
                    currSum += nums[end];
                }
                if (nums[start] == 1)
                {
                    sum++;
                    start++;
                    end++;
                    continue;
                }

                operations++;
                currSum = 3 - currSum;
                nums[start] = 1;
                nums[start + 1] ^= 1;
                nums[end] ^= 1;
                Console.WriteLine($"start = {start}, end = {end}, currSum = {currSum} | {nums[start]}, {nums[start + 1]}, {nums[end]}");
                
                sum++;
                start++;
                end++;
            }

            sum += currSum - nums[start-1];
            if (sum < n) return -1;
            return operations;
        }
    }
}