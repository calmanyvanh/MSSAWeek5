/*
Assignment5.3.1

You have a long flowerbed in which some of the plots are planted, and some are not. However, flowers cannot be planted in adjacent plots.

Given an integer array flowerbed containing 0's and 1's, where 0 means empty and 1 means not empty, and an integer n, return true if n new flowers can be planted in the flowerbed without violating the no-adjacent-flowers rule and false otherwise.

Example 1:

Input: flowerbed = [1,0,0,0,1], n = 1

Output: true

Example 2:

Input: flowerbed = [1,0,0,0,1], n = 2

Output: false
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        int[] flowerbed1 = { 1, 0, 0, 0, 1 };
        int n1 = 1;
        Console.WriteLine(CanPlaceFlowers(flowerbed1, n1)); // Output: true
        int[] flowerbed2 = { 1, 0, 0, 0, 1 };
        int n2 = 2;
        Console.WriteLine(CanPlaceFlowers(flowerbed2, n2)); // Output: false
    }
    static bool CanPlaceFlowers(int[] flowerbed, int n)
    {
        int count = 0;
        for (int i = 0; i < flowerbed.Length; i++)
        {
            if (flowerbed[i] == 0)
            {
                bool emptyLeft = (i == 0) || (flowerbed[i - 1] == 0);
                bool emptyRight = (i == flowerbed.Length - 1) || (flowerbed[i + 1] == 0);
                if (emptyLeft && emptyRight)
                {
                    flowerbed[i] = 1; // Plant a flower here
                    count++;
                }
            }
        }
        return count >= n;
    }
}
