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
        HashSet<int> seen = new HashSet<int>(); //HashSet does not allow duplicates vs List or Array
        foreach (int num in nums)
        {
            if (seen.Contains(num)) //checks whether number was alredy seen in the HashSet
            {
                return true;
            }
            seen.Add(num); //adds unseen number to the HashSet
        }
        return false;
    }
}