using System;
using System.Collections.Generic;
using System.Linq;

public class CashierSales
{
    public string Name { get; set; }
    public double SalesAmount { get; set; }
}

public class SalesService
{
    public int TotalCashiers(List<CashierSales> list) => list.Count();

    public double TotalSales(List<CashierSales> list) => list.Sum(x => x.SalesAmount);

    public double HighestSale(List<CashierSales> list) => list.Max(x => x.SalesAmount);

    public double LowestSale(List<CashierSales> list) => list.Min(x => x.SalesAmount);

    public double AverageSale(List<CashierSales> list) => list.Average(x => x.SalesAmount);
}
