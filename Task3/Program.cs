using System;

class Program
{
    static void Main()
    {
        NumberProcessor processor = new NumberProcessor();

        int[] nums = { 2, 5, 12, 7, 20, 3, 18 };

        Console.WriteLine("Even Numbers:");
        processor.ProcessNumbers(nums, n => n % 2 == 0);

        Console.WriteLine("\nNumbers Greater Than 10:");
        processor.ProcessNumbers(nums, n => n > 10);
    }
}
