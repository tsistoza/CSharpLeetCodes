// LeetCode 1497
using System;
using System.Collections.Generic;

namespace _1497
{
    public static class Globals
    {
        public static int[] arr = { 1, 2, 3, 4, 5, 10, 6, 7, 8, 9 };
        public static int k = 5;
    }

    public class Program
    {
        private static int[] remainder = new int[1000001];
        private static int[] invRemainder = new int[1000001];
        private (int, int, int) FindPairs(int element, int k)
        {
            int addend1 = 0, addend2 = 0;
            if (element != 0)
            {
                addend1 = k + (-element);
                addend2 = Math.Abs(-k + (-element));
            }
            int zero = Math.Abs(element);

            return (addend2, zero, addend1);
        }
        public bool CanArrange(int[] arr, int k)
        {
            if (k == 1) return true;
            Dictionary<int, int> numbersWithNoPairs = new Dictionary<int, int>();
            for (int i=0; i<arr.Length; i++)
            {
                // Possible Pairs
                int element = (arr[i] % k);

                // Look For A Pair
                bool foundPair = false;
                if (element < 0)
                {
                    foundPair = (invRemainder[Math.Abs(element)] > 0);
                    Console.WriteLine($"invRemainder[{element}]={invRemainder[Math.Abs(element)]}");
                }
                if (element >= 0)
                {
                    foundPair = (remainder[element] > 0);
                    Console.WriteLine($"remainder[{element}] = {remainder[element]}");
                }

                // If Found Remove element pairs from list, else add current addends into lists
                if (foundPair)
                {
                    if (element == 0)
                    {
                        numbersWithNoPairs.Remove(0);
                        remainder[0]--;
                        invRemainder[0]--;
                        continue;
                    }

                    int augend = 0;
                    int left = -k - element;
                    int right = k - element;
                    int mid = -element;
                    Console.WriteLine($"left={left}, mid={mid}, right={right}");
                    if (numbersWithNoPairs.ContainsKey(left)) augend = left;
                    else if (numbersWithNoPairs.ContainsKey(right)) augend = right;
                    else if (numbersWithNoPairs.ContainsKey(mid)) augend = mid;

                    (int addend2, int zero, int addend1) = FindPairs(augend, k);
                    Console.WriteLine($"Found Pair with value {element} + {augend} = {augend+element} --> {(augend+element) % k == 0}");
                    remainder[addend1]--;
                    invRemainder[addend2]--;
                    remainder[zero] = (augend > 0) ? remainder[zero] : remainder[zero] - 1;
                    invRemainder[zero] = (augend < 0) ? invRemainder[zero] : invRemainder[zero] - 1;
                    Console.WriteLine($"Decrementing: remainder[{addend1}]={remainder[addend1]}, invRemainder[{addend2}]={invRemainder[addend2]}, remainder[{zero}]={remainder[zero]}, invRemainder[{zero}]={invRemainder[zero]}");

                    if (numbersWithNoPairs[augend] <= 1) numbersWithNoPairs.Remove(augend);
                    else numbersWithNoPairs[augend]--;
                }
                else
                {
                    (int addend2, int zero, int addend1) = FindPairs(element, k);
                    if (element != 0)
                    {
                        Console.WriteLine($"{addend1} , {addend2}");
                        remainder[addend1]++;
                        invRemainder[addend2]++;
                    }
                    remainder[zero] = (element > 0) ? remainder[zero] : remainder[zero]+1;
                    invRemainder[zero] = (element < 0) ? invRemainder[zero] : invRemainder[zero]+1;
                    if (!numbersWithNoPairs.TryAdd(element, 1)) numbersWithNoPairs[element]++;
                    Console.WriteLine($"No Pair with value {element}: remainder[{addend1}] = {remainder[addend1]}, " +
                        $"inv[{addend2}] = {invRemainder[addend2]}, " +
                        $"remainder[{zero}]={remainder[zero]}, " +
                        $"invRemainder[{zero}]={invRemainder[zero]}");
                }
                Console.WriteLine("\n");
            }

            Console.Write("Dict --> ");
            foreach (int key in  numbersWithNoPairs.Keys)
            {
                Console.Write($"dict[{key}] = {numbersWithNoPairs[key]}\n");
            }
            Console.WriteLine();
            
            Console.WriteLine(numbersWithNoPairs.Count);
            return (numbersWithNoPairs.Count == 0);
        }
    }
}