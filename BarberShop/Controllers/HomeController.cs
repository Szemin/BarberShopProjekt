using BarberShop.Data;
using BarberShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BarberShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context; //Baza 

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }


        public IActionResult Index()
        {

            if (User.IsInRole("Admin"))
            {
                ViewBag.TotalReservations = _context.Reservations.Count();
                ViewBag.PendingReservations = _context.Reservations.Where(r => r.Status == "Oczekuj¹ca").Count();

                var earnings = _context.Reservations
                    .Include(r => r.Service)
                    .Where(r => r.Service != null && r.Status != "Anulowana" && r.Status != "Odrzucona")
                    .Sum(r => r.Service.Price);

                ViewBag.TotalEarnings = earnings;
                ViewBag.ServicesCount = _context.Services.Count();

                var stats = _context.Reservations
                    .Include(r => r.Service)
                    .Where(r => r.Service != null)
                    .GroupBy(r => r.Service.Name)
                    .Select(g => new {
                        Name = g.Key,
                        Count = g.Count()
                    })
                    .ToList();

                ViewBag.ChartLabels = stats.Select(x => x.Name).ToList();
                ViewBag.ChartData = stats.Select(x => x.Count).ToList();
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}