// LeetCode 1626
using System;
using System.Collections.Generic;

namespace _1626
{
    public static class Globals
    {
        public static int[] scores = { 99, 1 };
        public static int[] ages = { 1, 4 };
    }
    public class Compare : IComparer<(int, int)>
    {
        int IComparer<(int, int)>.Compare((int, int) x, (int, int) y)
        {
            if (x.Item2 < y.Item2) return -1;
            if (x.Item2 > y.Item2) return 1;
            if (x.Item1 < y.Item1) return -1;
            if (x.Item1 > y.Item1) return 1;
            return 0;
        }
    }
    public class Program
    {
        private void PrettyPrint((int, int)[] sorted)
        {
            Console.Write("{");
            for (int i=0; i<sorted.Length; i++)
                Console.Write($"({sorted[i].Item1}, {sorted[i].Item2}), ");
            Console.WriteLine("}\n");
        }

        public int BestTeamScore(int[] scores, int[] ages)
        {
            int n = scores.Length;
            (int, int)[] arr = new (int, int)[n];
            for (int i=0; i<n; i++) arr[i] = (scores[i], ages[i]);
            Array.Sort(arr, new Compare()); // Sorted By Age Ascending, if equal Sorted By score descending
            PrettyPrint(arr);

            int max = 0;
            int[] dp = new int[n];
            dp[0] = arr[0].Item1;
            max = dp[0];
            for (int i=1; i<n; i++)
            {
                int currScore = arr[i].Item1, currAge = arr[i].Item2;
                for (int j=0; j<i; j++)
                {
                    if (arr[j].Item1 > currScore)
                    {
                        dp[i] = Math.Max(currScore, dp[i]);
                        max = Math.Max(max, dp[i]);
                        continue;
                    }

                    Console.WriteLine($"dp[{i}] = {dp[i]}, dp[{j}] = {dp[j]},  currScore = {currScore}, currAge = {currAge}");
                    dp[i] = Math.Max(dp[i], dp[j] + currScore);
                    Console.WriteLine($"dp[{i}] = {dp[i]}");
                }
                
                max = Math.Max(max, dp[i]);
            }

            return max;
        }
    }
}
