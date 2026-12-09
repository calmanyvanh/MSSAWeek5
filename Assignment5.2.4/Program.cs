/*
Assingment5.2.4

Write a program in C# Sharp to check whether a given string is Palindrome or not using recursion.
Test Data :
Input a string : RADAR
Expected Output :
The string is Palindrome.

*/

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Input a string: ");
        string input = Console.ReadLine();

        if (IsPalindrome(input, 0, input.Length - 1))
        {
            Console.WriteLine("The string is Palindrome.");
        }
        else
        {
            Console.WriteLine("The string is not Palindrome.");
        }
    }
    static bool IsPalindrome(string str, int left, int right)
    {
        // Base case: If left index is greater than or equal to right index
        if (left >= right)
            return true;
        // Check if characters at left and right indices are the same
        if (str[left] != str[right])
            return false;
        // Recursive call moving towards the center of the string
        return IsPalindrome(str, left + 1, right - 1);
    }
}