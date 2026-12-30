// LeetCode 3530
using System;
using System.Collections.Generic;
using System.Numerics;

namespace _3530
{
    public static class Globals
    {
        public static int n = 3;
        public static int[][] edges = new int[2][]
        {
            new int[2] { 0, 1 },
            new int[2] { 1, 2 }
        };
        public static int[] score = { 95425, 24457, 13019 };
    }
    public class Program
    {
        public int MaxProfit(int n, int[][] edges, int[] score)
        {
            int[] indegrees = new int[n];
            int target = (1 << n); // (number with n set bits) + 1
            int[] dp = new int[target];
            Array.Fill(dp, -1);
            dp[0] = 0;

            for (int i=0; i<edges.Length; i++)
            {
                int start = edges[i][0];
                int end = edges[i][1];
                int maskStart = (1 << start);
                int maskEnd = (1 << end);
                indegrees[end] |= (maskStart);
            }

            for (int i=0; i<target; i++) // Iterate through every single possible combination
            {
                if (dp[i] == -1) continue;
                int pos = BitOperations.PopCount((uint)i) + 1; // Get The Number Of Set Bits

                for (int j=0; j<n; j++)
                {
                    int newMask = i | (1 << j);

                    // if jth bit is set or i does not contain the prequisite nodes then continue
                    bool check = (i & indegrees[j]) != indegrees[j];
                    if ((i & (1 << j)) > 0 || check)
                    {
                        if (check) dp[newMask] = -1;
                        string debug = Convert.ToString(newMask, 2);
                        Console.WriteLine($"NewMask is not possible: newMask={debug}, dp[{debug}] = {dp[newMask]}");
                        continue;
                    }
                    dp[newMask] = Math.Max(dp[newMask], dp[i] + score[j] * pos);
                    string bin = Convert.ToString(newMask, 2);
                    Console.WriteLine($"currMask={Convert.ToString(i, 2)}, targetMask = {Convert.ToString(target, 2)}, newMask={bin}, dp[{bin}] = {dp[newMask]}");
                }
            }

            return dp[target-1];
        }
    }
}
