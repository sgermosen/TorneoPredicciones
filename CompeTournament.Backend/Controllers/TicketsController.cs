namespace CompeTournament.Backend.Controllers
{
    using CompeTournament.Backend.Betting.Bets;
    using CompeTournament.Backend.Home;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.RateLimiting;
    using System.Threading.Tasks;

    [Route("boleto")]
    [EnableRateLimiting("tickets")]
    public class TicketsController : Controller
    {
        private const string BadCode = "El código tiene 8 letras y números, como 7KQ4-MX2D.";

        private readonly ITicketService _tickets;

        public TicketsController(ITicketService tickets)
        {
            _tickets = tickets;
        }

        [HttpGet]
        public IActionResult Index(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return View();
            }

            var code = BetCode.Read(codigo);
            return code == null ? Missing(codigo, BadCode) : RedirectToAction(nameof(Show), new { code });
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> Show(string code)
        {
            var known = BetCode.Read(code);
            if (known == null)
            {
                return Missing(code, BadCode);
            }

            if (User.Identity.IsAuthenticated)
            {
                return LocalRedirect($"/app/jugadas/{known}");
            }

            var ticket = await _tickets.FindAsync(known);
            return ticket == null ? Missing(code, "No hay un boleto compartido con ese código.") : View(ticket);
        }

        private IActionResult Missing(string code, string message)
        {
            Response.StatusCode = 404;
            ModelState.AddModelError("codigo", message);
            ViewData["Code"] = code;
            return View(nameof(Index));
        }
    }
}
