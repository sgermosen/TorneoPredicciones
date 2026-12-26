namespace CompeTournament.Backend.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Authorize]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class AppController : Controller
    {
        [HttpGet("/app/{**path}")]
        public IActionResult Index() => View();
    }
}
