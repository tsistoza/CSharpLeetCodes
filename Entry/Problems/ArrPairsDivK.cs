// LeetCode 1497
using System;
using System.Collections.Generic;

namespace _1497
{
    public static class Globals
    {
        public static int[] arr = { 1, 2, 3, 4, 5, 6 };
        public static int k = 10;
    }

    public class Program
    {
        public bool CanArrange(int[] arr, int k)
        {
            /* INTUITION
             * 
             * sum(arr[i] + arr[k]) % k == 0
             * 
             * We can easily find it by converting the element so that its just in the range of [0, k-1].
             * Just Modulo the elements by k, this will handle all the possible pairs
             * Ex) arr[i] = -21, k = 5
             *     arr[i] = (-21 % 5) = -1
             *     We can confirm this works because every single possible pair given element x that you convert into range of [0, k-1], there is only one number that matches
             *     Pairs: -4, 1, 6 --> Converted ( -4+5=1, 1, 6%5=1 ) --> ( 1, 1, 1 )
             *     I need element 1 to complete the pair
             *     
             * Ex) arr[i] = -8, k = 5
             *     arr[i] = (-8 % 5) = -3
             *     Pairs: -2, 3, 8 --> Converted ( -2+5=3, 3, 8%5=3 ) --> ( 3, 3, 3 )
             *     I need element 3 to complete the pair
             */
            int[] freq = new int[k];
            int noPairs = 0;
            for (int i=0; i<arr.Length; i++)
            {
                int x = (((arr[i] % k) + k) % k);

                // Found Pair
                if (freq[x] > 0)
                {
                    freq[x]--;
                    noPairs--;
                }
                else
                {
                    freq[(x == 0) ? 0 : k - x]++;
                    noPairs++;
                }
            }

            return (noPairs == 0);
        }
    }
}