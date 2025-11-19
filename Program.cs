using System;

public class Solution
{
    public bool IsPowerOfTwo(int n)
    {
        if (n < 1)
            return false;

        while (n % 3 == 0)
            n /= 3;

        return n == 1;
    }
}

class Program
{
    static void Main()
    {
        Solution solution = new Solution();

        Console.Write("請輸入一個整數: ");
        int number = Convert.ToInt32(Console.ReadLine());

        bool result = solution.IsPowerOfTwo(number);
        Console.WriteLine($"{number} {(result ? "是" : "不是")} 3 的指數");
    }
}
