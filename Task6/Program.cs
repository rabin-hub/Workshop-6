using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var bookings = new List<Booking>
        {
            new Booking { CustomerName = "Suman", Destination = "Pokhara", Price = 12000, DurationInDay = 5, IsInternational = false },
            new Booking { CustomerName = "Anita", Destination = "Kathmandu", Price = 8000, DurationInDay = 6, IsInternational = false },
            new Booking { CustomerName = "Ramesh", Destination = "Bangkok", Price = 25000, DurationInDay = 7, IsInternational = true },
            new Booking { CustomerName = "Maya", Destination = "Chitwan", Price = 15000, DurationInDay = 3, IsInternational = false },
            new Booking { CustomerName = "David", Destination = "Delhi", Price = 11000, DurationInDay = 6, IsInternational = true },
            new Booking { CustomerName = "Kiran", Destination = "Lumbini", Price = 13000, DurationInDay = 5, IsInternational = false },
            new Booking { CustomerName = "Sara", Destination = "Tokyo", Price = 55000, DurationInDay = 10, IsInternational = true }
        };

        var service = new BookingService();
        var report = service.GenerateReport(bookings);

        Console.WriteLine();
        Console.WriteLine("{0,-20} {1,-20} {2,-12} {3,10}", "CustomerName", "Destination", "Category", "Price (Rs)");
        Console.WriteLine(new string('-', 65));

        foreach (var item in report)
        {
            Console.WriteLine("{0,-20} {1,-20} {2,-12} {3,10:N0}", item.CustomerName, item.Destination, item.Category, item.Price);
        }

        if (report.Count == 0)
            Console.WriteLine("No bookings matched the filter (Price > Rs.10,000 and Duration > 4 days).");
    }
}
