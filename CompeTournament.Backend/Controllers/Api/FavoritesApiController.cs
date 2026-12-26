namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.AspNetCore.Mvc;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    [Route("api/favorites")]
    public class FavoritesApiController : ApiControllerBase
    {
        private readonly IFavoriteService _favorites;

        public FavoritesApiController(IFavoriteService favorites)
        {
            _favorites = favorites;
        }

        [HttpGet]
        public async Task<ActionResult<List<FavoriteDto>>> Get() => Ok(await _favorites.GetAsync(CurrentUserId));

        [HttpPut("{kind}/{key:maxlength(30)}")]
        public async Task<IActionResult> Add(FavoriteKind kind, string key) => FromResult(await _favorites.AddAsync(CurrentUserId, kind, key));

        [HttpDelete("{kind}/{key:maxlength(30)}")]
        public async Task<IActionResult> Remove(FavoriteKind kind, string key)
        {
            await _favorites.RemoveAsync(CurrentUserId, kind, key);
            return NoContent();
        }
    }
}
