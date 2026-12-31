// Leetcode 3011
using System;
using System.Collections.Generic;
using System.Numerics;

namespace _3011
{
    public static class Globals
    {
        public static int[] nums = { 75, 34, 30 };
    }
    public class Program
    {

        public bool isSorted(int[] nums)
        {
            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i - 1] > nums[i]) return false;
            }
            return true;
        }

        public bool CanSortArrayI(int[] nums)
        {
            if (isSorted(nums)) return true;
            int minCurrSegment = int.MaxValue, maxLastSegment = 0, maxCurrSegment = 0;
            int prevSegBitCount = BitOperations.PopCount((uint)nums[0]);
            for (int i=0; i<nums.Length; i++)
            {
                int currSegBitCount = BitOperations.PopCount((uint)nums[i]);
                if (currSegBitCount != prevSegBitCount)
                {
                    Console.WriteLine($"prevSegBC={prevSegBitCount}, currBC = {currSegBitCount}, maxLastSegment = {maxLastSegment}, minCurrSeg = {minCurrSegment}, maxCurrSeg = {maxCurrSegment}");
                    maxLastSegment = maxCurrSegment;
                    prevSegBitCount = currSegBitCount;
                    maxCurrSegment = 0;
                    minCurrSegment = int.MaxValue;
                }
                maxCurrSegment = Math.Max(maxCurrSegment, nums[i]);
                minCurrSegment = Math.Min(minCurrSegment, nums[i]);
                if (maxLastSegment > minCurrSegment) return false;
            }

            return true;
        }
    }
}