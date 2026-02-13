using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSSystem.Data;
using System;
using System.Linq;

[Authorize(Roles = "Admin")]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult DailySales(DateTime? date)
    {
        var selectedDate = date ?? DateTime.Today;

        var sales = _context.Sales
            .Include(s => s.User)
            .Where(s => s.SaleDate.Date == selectedDate.Date)
            .ToList();

        ViewBag.SelectedDate = selectedDate;
        ViewBag.TotalRevenue = sales.Sum(s => s.TotalAmount);
        ViewBag.TotalSales = sales.Count;

        return View(sales);
    }
    public IActionResult ExportCsv(DateTime? date)
    {
        var selectedDate = date ?? DateTime.Today;

        var sales = _context.Sales
            .Where(s => s.SaleDate.Date == selectedDate.Date)
            .ToList();

        var csv = "InvoiceNo,Date,TotalAmount\n";

        foreach (var sale in sales)
        {
            csv += $"{sale.InvoiceNo},{sale.SaleDate},{sale.TotalAmount}\n";
        }

        return File(System.Text.Encoding.UTF8.GetBytes(csv),
            "text/csv",
            "DailySalesReport.csv");
    }
  
    public IActionResult Summary()
    {
        var totalRevenue = _context.Sales.Sum(s => s.TotalAmount);
        var totalSales = _context.Sales.Count();

        ViewBag.TotalRevenue = totalRevenue;
        ViewBag.TotalSales = totalSales;

        return View();
    }

}
