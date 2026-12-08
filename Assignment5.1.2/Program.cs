/*
Assignment5.1.2

Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.

Test Data :

Enter a number: 1234

Expected Output :

The sum of the digits of the number 1234 is : 10
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());
        int sum = CalculateSumOfDigits(number);
        Console.WriteLine($"The sum of the digits of the number {number} is : {sum}");
    }
    static int CalculateSumOfDigits(int num)
    {
        int sum = 0;
        Console.WriteLine($"Calculating the sum of digits for: {num}");
        while (num != 0)
        
        {
            sum += num % 10; // Returns and adds the last digit to sum

            num /= 10; // Removes the last digit

            Console.WriteLine($"Current sum: {sum}, Remaining number: {num}");

        }
        
        return sum;
    }
}
