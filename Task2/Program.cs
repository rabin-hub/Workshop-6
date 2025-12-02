using System;

class Program
{
    static void Main()
    {
        Calculate calc;

        calc = ArithmeticOperations.Add;
        Console.WriteLine("Addition: " + calc(10, 5));

        calc = ArithmeticOperations.Subtract;
        Console.WriteLine("Subtraction: " + calc(10, 5));

        double price = 1000;

        Console.WriteLine("Festival: " +
            DiscountService.CalculateFinalPrice(price, DiscountService.FestivalDiscount));

        Console.WriteLine("Seasonal: " +
            DiscountService.CalculateFinalPrice(price, DiscountService.SeasonalDiscount));

        Console.WriteLine("No Discount: " +
            DiscountService.CalculateFinalPrice(price, DiscountService.NoDiscount));

        Console.WriteLine("Lambda 30%: " +
            DiscountService.CalculateFinalPrice(price, p => p * 0.70));
    }
}
