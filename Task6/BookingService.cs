using System.Collections.Generic;
using System.Linq;

public class BookingService
{
    public List<BookingReportItem> GenerateReport(List<Booking> bookings)
    {
        return bookings
            .Where(b => b.Price > 10000 && b.DurationInDay > 4)
            .Select(b => new BookingReportItem
            {
                CustomerName = b.CustomerName,
                Destination = b.Destination,
                Category = b.IsInternational ? "International" : "Domestic",
                Price = b.Price
            })
            .OrderBy(item => item.Category == "International") // Domestic (false) first, International (true) next
            .ThenBy(item => item.Price)
            .ToList();
    }
}
