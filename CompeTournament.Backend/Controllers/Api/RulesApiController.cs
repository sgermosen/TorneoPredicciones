namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.AspNetCore.Mvc;

    [Route("api/rules")]
    public class RulesApiController : ApiControllerBase
    {
        private readonly HouseRules _rules;

        public RulesApiController(HouseRules rules)
        {
            _rules = rules;
        }

        [HttpGet]
        public ActionResult<HouseRulesDto> Get() => Ok(_rules.General());

        [HttpGet("{sport}")]
        public ActionResult<HouseRulesDto> Get(string sport)
        {
            var rules = _rules.ForSport(sport);
            return rules == null ? NotFound(new { message = "No tenemos ese deporte." }) : Ok(rules);
        }
    }
}
