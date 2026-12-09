/*
Assignment5.2.1

Given a string s consisting of words and spaces, return the length of the last word in the string. A word is a maximal substring consisting of non-space characters only.

Example 1:

Input: s = "Hello World"
Output: 5
Explanation: The last word is "World" with length 5.
Example 2:

Input: s = " fly me to the moon "
Output: 4
Explanation: The last word is "moon" with length 4.
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        string s = "Hello World";
        int lengthOfLastWord = LengthOfLastWord(s);
        Console.WriteLine(lengthOfLastWord); // Output: 5
        s = " fly me to the moon ";
        lengthOfLastWord = LengthOfLastWord(s);
        Console.WriteLine(lengthOfLastWord); // Output: 4
    }
    static int LengthOfLastWord(string s)
    {
        if (string.IsNullOrWhiteSpace(s))
            return 0;
        string[] words = s.Trim().Split(' ');
        return words[words.Length - 1].Length;
    }
}