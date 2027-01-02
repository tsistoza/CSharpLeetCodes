// LeetCode 2140
using System;
using System.Collections.Generic;

namespace _2140
{
    public static class Globals
    {
        public static int[,] questions = new int[4, 2] { { 3, 2 }, { 4, 3 }, { 4, 4 }, { 2, 5 } };
    }

    public class Program
    {
        public long MostPointsI(int[,] questions)
        {
            int n = questions.GetLength(0);
            long max = long.MinValue;
            long[] dp = new long[n];

            for (int i=n-1; i>=0; i--)
            {
                int score = questions[i,0], brainpower = questions[i,1];
                int index = i + brainpower + 1;
                if (index >= n) dp[i] = (i+1 >= n) ? score : Math.Max(score, dp[i+1]);
                else dp[i] = Math.Max(score + dp[index], dp[i + 1]);
                max = Math.Max(dp[i], max);
                Console.WriteLine($"Max = {max}, dp[{i}] = {dp[i]} --> score = {score} & brainpower = {brainpower}, index = {index}, otherwise = {index+1}");
            }

            return max;
        }

    }
}