/*
You are climbing a staircase. It takes n steps to reach the top.

Each time you can either climb 1 or 2 steps. In how many distinct ways can you climb to the top?


Example 1:

Input: n = 2

Output: 2

Explanation: There are two ways to climb to the top.

1. 1 step + 1 step

2. 2 steps


Example 2:

Input: n = 3

Output: 3

Explanation: There are three ways to climb to the top.

1. 1 step + 1 step + 1 step

2. 1 step + 2 steps

3. 2 steps + 1 step

*/

using System;

class Program
{
    static void Main(string[] args)
    {
        int n = 5; // Example input
        int result = ClimbStairs(n);
        Console.WriteLine(result); // Output: 8
    }
    static int ClimbStairs(int n)
    {
        if (n <= 1)
            return 1;
        int[] dp = new int[n + 1];
        dp[0] = 1; // Base case: 1 way to stay at the ground (0 steps)
        dp[1] = 1; // Base case: 1 way to climb 1 step
        for (int i = 2; i <= n; i++)
        {
            dp[i] = dp[i - 1] + dp[i - 2]; // Recurrence relation
        }
        return dp[n];
    }
}
