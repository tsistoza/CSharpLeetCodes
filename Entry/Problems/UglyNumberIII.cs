using System;
using System.Collections.Generic;

namespace _1201
{
    public static class Globals
    {
        public static int n = 1000000000;
        public static int a = 2;
        public static int b = 217983653;
        public static int c = 336916467;
    }
    public class Program
    {
        private long lcmAB = 0;
        private long lcmAC = 0;
        private long lcmBC = 0;
        private long lcmABC = 0;
        private long FindGCD(long a, long b)
        {
            long remainder = b % a;
            while (remainder > 0)
            {
                b = a;
                a = remainder;
                remainder = b % a;
            }
            return a;
        }
        private long FindLCM(long a, long b)
        {
            if (a > b) return (a * b) / FindGCD(b, a);
            return (a * b) / FindGCD(a, b);
        }
        private int CountUglyNumbers(long mid, int a, int b, int c)
        {
            int numA = (int)(mid / a), numB = (int)(mid / b), numC = (int) (mid / c);

            int nLcmAB = (int)(mid / lcmAB);
            int nLcmAC = (int)(mid / lcmAC);
            int nLcmBC = (int)(mid / lcmBC);
            int nLcmABC = (int)(mid / lcmABC);

            return (numA + numB + numC) - (nLcmAB + nLcmAC + nLcmBC) + nLcmABC;
        }
        public int NthUglyNumber(int n, int a, int b, int c)
        {
            lcmAB = FindLCM(a, b);
            lcmAC = FindLCM(a, c);
            lcmBC = FindLCM(b, c);
            lcmABC = FindLCM(lcmAB, c);
            Console.WriteLine($"AB = {lcmAB}, AC = {lcmAC}, BC = {lcmBC}, lcmABC = {lcmABC}");

            int left = 1, right = (int)2e9;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int count = CountUglyNumbers(mid, a, b, c);
                Console.WriteLine($"left = {left}, right = {right}, mid = {mid}, count={count}");
                if (count < n)
                {
                    left = mid + 1;
                    continue;
                }
                else right = mid - 1;
            }
            Console.WriteLine($"count = {CountUglyNumbers(left, a, b, c)}");
            return left;
        }
    }
}
