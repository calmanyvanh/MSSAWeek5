/*
    Given a non-empty array of integers nums, every element appears twice except for one. Find that single one.

Example 1:

Input: nums = [2,2,1]

Output: 1

Example 2:

Input: nums = [4,1,2,1,2]

Output: 4

Example 3:

Input: nums = [1]

Output: 1
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        int[] nums1 = { 2, 2, 1 };
        Console.WriteLine(SingleNumber(nums1)); // Output: 1
        int[] nums2 = { 4, 1, 2, 1, 2 };
        Console.WriteLine(SingleNumber(nums2)); // Output: 4
        int[] nums3 = { 1 };
        Console.WriteLine(SingleNumber(nums3)); // Output: 1
    }
    static int SingleNumber(int[] nums)
    {
        int result = 0;
        foreach (int num in nums)
        {
            result ^= num; // XOR operation
        }
        return result;
    }
}