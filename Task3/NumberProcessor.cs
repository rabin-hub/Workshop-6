using System;

public class NumberProcessor
{
    public void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (var num in numbers)
        {
            if (condition(num))
                Console.WriteLine(num);
        }
    }
}
