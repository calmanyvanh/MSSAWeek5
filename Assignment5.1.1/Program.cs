/*
Assignment5.1.1
Given an integer x, return true if x is a palindrome, and false otherwise.

Example 1:

Input: x = 121

Output: true

Explanation: 121 reads as 121 from left to right and from right to left.

Example 2:

Input: x = -121

Output: false

Explanation: From left to right, it reads -121. From right to left, it becomes 121-. Therefore it is not a palindrome.
*/ 

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(IsPalindrome(1234321)); // test data
        Console.WriteLine(IsPalindrome(-12121)); // test data
        Console.WriteLine(IsPalindrome(1234)); // test data
        Console.WriteLine(IsPalindrome(33433)); // test data
    }
    static bool IsPalindrome(int x)
    {
        
        if (x < 0) return false;
        int original = x; //save the original value of x to compare later
        int reversed = 0;
        while (x > 0)
        {
            int digit = x % 10; //extract the last digit of x
            reversed = reversed * 10 + digit; //shift the digits of reversed to the left and add the new digit
            x /= 10; //remove the last digit from x
        }
        return original == reversed; 
    }
}

