using System;
using System.Collections.Generic;
using System.Linq;

public class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

public class BookService
{
    public List<Book> GetPremiumBooks(List<Book> books)
        => books.Where(b => b.Price > 1000).ToList();

    public void PrintBooks(List<Book> books)
    {
        foreach (var b in books)
            Console.WriteLine($"{b.Title} - Rs. {b.Price}");
    }
}
