using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var sales = new List<CashierSales>
        {
            new CashierSales { Name = "Cashier A", SalesAmount = 4500 },
            new CashierSales { Name = "Cashier B", SalesAmount = 7600 },
            new CashierSales { Name = "Cashier C", SalesAmount = 3200 },
            new CashierSales { Name = "Cashier D", SalesAmount = 9800 }
        };

        var salesService = new SalesService();
        Console.WriteLine("Total Cashiers: " + salesService.TotalCashiers(sales));
        Console.WriteLine("Total Sales: " + salesService.TotalSales(sales));
        Console.WriteLine("Highest Sale: " + salesService.HighestSale(sales));
        Console.WriteLine("Lowest Sale: " + salesService.LowestSale(sales));
        Console.WriteLine("Average Sale: " + salesService.AverageSale(sales));

        var applicants = new List<Applicant>
        {
            new Applicant { Name = "Rabin", Age = 20 },
            new Applicant { Name = "Kritika", Age = 17 },
            new Applicant { Name = "Aayush", Age = 19 },
            new Applicant { Name = "Bibek", Age = 22 }
        };

        var applicantService = new ApplicantService();
        Console.WriteLine("\nAny applicant under 18? " + applicantService.AnyUnder18(applicants));
        Console.WriteLine("All applicants above 16? " + applicantService.AllAbove16(applicants));

        var songs = new List<Music>
        {
            new Music { Title = "Song A", DurationInSeconds = 180 },
            new Music { Title = "Song B", DurationInSeconds = 245 },
            new Music { Title = "Song C", DurationInSeconds = 400 },
            new Music { Title = "Song D", DurationInSeconds = 800 }
        };

        var musicService = new MusicService();

        var firstSong = musicService.FirstSong(songs);
        var lastSong = musicService.LastSong(songs);
        var firstAbove4Min = musicService.FirstAboveSeconds(songs, 240);
        var firstAbove10MinSafe = musicService.FirstOrDefaultAboveSeconds(songs, 600);

        Console.WriteLine("\nFirst Song: " + firstSong.Title);
        Console.WriteLine("Last Song: " + lastSong.Title);
        Console.WriteLine("First song above 4 minutes: " + firstAbove4Min.Title);
        Console.WriteLine("First song above 10 minutes: " + (firstAbove10MinSafe != null ? firstAbove10MinSafe.Title : "None"));
    }
}
