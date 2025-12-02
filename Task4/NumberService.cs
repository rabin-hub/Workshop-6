using System;
using System.Collections.Generic;
using System.Linq;

public class NumberService
{
    public List<int> GetSquaredNumbers(List<int> numbers)
        => numbers.Select(n => n * n).ToList();

    public void PrintNumbers(List<int> numbers)
    {
        foreach (var n in numbers)
            Console.WriteLine(n);
    }
}
