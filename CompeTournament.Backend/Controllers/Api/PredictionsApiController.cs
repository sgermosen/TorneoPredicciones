namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Tournaments;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("api/predictions")]
    public class PredictionsApiController : ApiControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IPredictionService _predictionService;

        public PredictionsApiController(ApplicationDbContext context, IPredictionService predictionService)
        {
            _context = context;
            _predictionService = predictionService;
        }

        [HttpGet("mine")]
        public async Task<ActionResult<List<PredictionDto>>> Mine([FromQuery] int? groupId)
        {
            var userId = CurrentUserId;

            var query = _context.Predictions.Where(p => p.CreatedBy == userId);
            if (groupId.HasValue)
            {
                query = query.Where(p => p.Match.GroupId == groupId.Value);
            }

            var predictions = await query
                .AsNoTracking()
                .ToListAsync();

            return Ok(predictions.Select(p => p.ToDto()).ToList());
        }

        [HttpPost]
        public async Task<ActionResult<PredictionDto>> Upsert([FromBody] PredictionRequest request)
        {
            return FromResult(await _predictionService.SaveAsync(CurrentUserId, request));
        }
    }
}
