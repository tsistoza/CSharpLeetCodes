// LeetCode 2088
using System;
using System.Collections.Generic;

namespace _2088
{
    public static class Globals
    {
        public static int[][] grid = new int[4][]
        {
            new int[3] { 0, 1, 1 },
            new int[3] { 1, 1, 1 },
            new int[3] { 1, 0, 1 },
            new int[3] { 1, 1, 1 }
        };
    }
    public class Program
    {
        public int CountPyramids(int[][] grid)
        {
            int r = grid.Length, c = grid[0].Length;
            int[,] dp = new int[r, c];
            int ans = 0;
            for (int i=r-1; i>=0; i--)
            {
                for (int j=0; j<c; j++)
                {
                    if (grid[i][j] == 0) dp[i, j] = -1;
                    else if (i == r - 1 || j == 0 || j == c - 1) continue;
                    else
                    {
                        int hLeft = dp[i + 1, j - 1];
                        int hRight = dp[i + 1, j + 1];
                        int hMid = dp[i + 1, j];
                        Console.WriteLine($"i = {i}, j = {j}, hLeft = {hLeft}, hRight = {hRight}");
                        dp[i, j] = Math.Min(hLeft, Math.Min(hRight, hMid)) + 1;
                        ans += dp[i, j];
                    }
                }
            }

            for (int i=0; i<r; i++)
            {
                for (int j=0; j<c; j++)
                {
                    if (grid[i][j] == 0) continue;
                    else if (i == 0 || j == 0 || j == c - 1) dp[i, j] = 0;
                    else
                    {
                        int tLeft = dp[i - 1, j - 1];
                        int tRight = dp[i - 1, j + 1];
                        int tMid = dp[i - 1, j];
                        Console.WriteLine($"i = {i}, j = {j}, tLeft = {tLeft}, tRight = {tRight}");
                        dp[i, j] = Math.Min(tLeft, Math.Min(tRight, tMid)) + 1;
                        ans += dp[i, j];
                    }
                }
            }

            return ans;
        }
    }
}
