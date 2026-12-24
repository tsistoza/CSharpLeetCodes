using System;
using System.Collections.Generic;

namespace _2262
{
    public static class Globals
    {
        public static string s = "code";
    }
    public class Program
    {
        public long AppealSum(string s)
        {
            int n = s.Length;
            Dictionary<char, int> map = new Dictionary<char, int>();

            long[] dp = new long[n];
            long sum = 0;
            for (int i=0; i<n; i++)
            {
                // If there is a duplicate, then dp[i] = dp[i-1] + (currIndex - lastOccurenceOfThisChar)
                // Else dp[i] = dp[i-1] + currIndex + 1;
                // The pattern in particular is difficult to catch, i recommend just writing down a couple examples and comparing them, i used abcde, abcdcec, abbcbd
                // And just write out the number added per index
                if (map.ContainsKey(s[i]))
                {
                    dp[i] = dp[i - 1] + (i - map[s[i]]);
                    map[s[i]] = i;
                } 
                else
                {
                    dp[i] = (i == 0) ? 1 : dp[i - 1] + i + 1;
                    map.Add(s[i], i);
                }

                sum += dp[i];
                Console.WriteLine($"dp[{i}] = {dp[i]}, sum = {sum}");
            }

            return sum;
        }
    }
}
