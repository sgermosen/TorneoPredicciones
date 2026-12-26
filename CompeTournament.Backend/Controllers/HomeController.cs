using System.Diagnostics;
using System.Threading.Tasks;
using CompeTournament.Backend.Home;
using CompeTournament.Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace CompeTournament.Backend.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILandingService _landing;

        public HomeController(ILandingService landing)
        {
            _landing = landing;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                return LocalRedirect("/app");
            }

            return View(await _landing.GetAsync());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? code)
        {
            ViewData["StatusCode"] = code;
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
