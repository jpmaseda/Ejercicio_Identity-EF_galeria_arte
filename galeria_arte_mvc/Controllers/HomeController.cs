using galeria_arte_mvc.Data;
using galeria_arte_mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace galeria_arte_mvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly GaleriaDbContext _context;

        public HomeController(ILogger<HomeController> logger, GaleriaDbContext context)
        {
            _logger = logger;
            _context = context;
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var total = await _context.Obras.CountAsync();

            var random = new Random();
            var skip = random.Next(0, Math.Max(0, total - 4));

            var obras = await _context.Obras
                .Skip(skip)
                .Take(4)
                .Include(o => o.Artista)
                .ToListAsync();

            //var obras = await _context.Obras
            //    //.Take(6)
            //    .Include(o => o.Artista)
            //    .ToListAsync();

            var expos =await _context.Exposiciones
                .Include(e => e.ObrasExpuestas)
                .ToListAsync();

            var homeModel = new HomeViewModel { Exposiciones = expos, Obras = obras };

            return View(homeModel);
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
