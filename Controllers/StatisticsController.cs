using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NezabudkaDreams.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NezabudkaDreams.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatisticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? year)
        {
            // Если год не указан, берём текущий
            int selectedYear = year ?? DateTime.Now.Year;

            // Получаем заказы за выбранный год
            var orders = await _context.Orders
                .Where(o => o.OrderDate.Year == selectedYear)
                .ToListAsync();

            // Подсчёт продаж по месяцам (1–12)
            var monthlySales = new decimal[12];
            var monthlyCounts = new int[12];

            foreach (var order in orders)
            {
                int monthIndex = order.OrderDate.Month - 1; // 0-11
                monthlySales[monthIndex] += order.TotalAmount;
                monthlyCounts[monthIndex]++;
            }

            // Передаём данные в ViewBag
            ViewBag.SelectedYear = selectedYear;
            ViewBag.MonthlySales = monthlySales;
            ViewBag.MonthlyCounts = monthlyCounts;
            ViewBag.TotalRevenue = monthlySales.Sum();
            ViewBag.TotalOrders = monthlyCounts.Sum();

            return View();
        }
    }
}