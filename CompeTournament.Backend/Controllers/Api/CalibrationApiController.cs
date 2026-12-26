namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [Route("api/calibration")]
    public class CalibrationApiController : ApiControllerBase
    {
        private readonly ICalibrationReader _reader;

        public CalibrationApiController(ICalibrationReader reader)
        {
            _reader = reader;
        }

        [HttpGet]
        public async Task<ActionResult<CalibrationDto>> Get([FromQuery] CalibrationQuery query) => Ok(await _reader.GetAsync(query));
    }
}
