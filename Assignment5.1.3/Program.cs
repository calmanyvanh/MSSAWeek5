/*
Assignment5.1.3

Given an integer array nums, return true if any value appears at least twice in the array, and return false if every element is distinct.

Example 1:

Input: nums = [1,2,3,1]

Output: true

Example 2:

Input: nums = [1,2,3,4]

Output: false

Example 3:

Input: nums = [1,1,1,3,3,4,3,2,4,2]

Output: true
*/


using System;

class Program
{
    static void Main(string[] args)
    {
        int[] nums1 = { 1, 2, 3, 1 };
        Console.WriteLine(ContainsDuplicate(nums1)); // Output: true
        int[] nums2 = { 1, 2, 3, 4 };
        Console.WriteLine(ContainsDuplicate(nums2)); // Output: false
        int[] nums3 = { 1, 1, 1, 3, 3, 4, 3, 2, 4, 2 };
        Console.WriteLine(ContainsDuplicate(nums3)); // Output: true
    }
    static bool ContainsDuplicate(int[] nums)
    {
        Dictionary<int, int> numCounts = new Dictionary<int, int>();
        foreach (int num in nums)
        {
            if (numCounts.ContainsKey(num))
            {
                return true; // Duplicate found
            }
            else
            {
                numCounts[num] = 1; // Add number to dictionary
            }
        }
        return false;
    }
}
