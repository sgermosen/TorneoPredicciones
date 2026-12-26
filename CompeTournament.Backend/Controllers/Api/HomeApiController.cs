namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Home;
    using CompeTournament.Shared.Home;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("api/home")]
    public class HomeApiController : ApiControllerBase
    {
        private readonly IHomeService _home;

        public HomeApiController(IHomeService home)
        {
            _home = home;
        }

        [HttpGet]
        public async Task<ActionResult<HomeDto>> Get() => Ok(await _home.GetAsync(CurrentUserId));
    }
}
