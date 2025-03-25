using LockheedMartin.Data;
using LockheedMartin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Numerics;

namespace LockheedMartin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index(int? planeId)
        {
            if (planeId.HasValue)
            {
                var plane = _context.Planes.Find(planeId);
                ViewData["SelectedPlaneId"] = plane.Id;
                ViewData["SelectedPlaneName"] = plane.Name;
            }
            else
            {
                ViewData["PlaneId"] = new SelectList(_context.Planes, "Id", "Name");
                ViewData["SelectedPlaneId"] = null;
                ViewData["SelectedPlaneName"] = null;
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
