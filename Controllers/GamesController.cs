using BrevilleGames.Data;
using BrevilleGames.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BrevilleGames.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GamesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Games
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Game>>> GetGames([FromQuery] string? search, [FromQuery] string? sort)
        {
            IQueryable<Game> q = _context.Games.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                q = q.Where(g => g.Title.ToLower().Contains(s) || (g.Genre != null && g.Genre.ToLower().Contains(s)));
            }

            q = sort switch
            {
                "title" => q.OrderBy(g => g.Title),
                "year" => q.OrderByDescending(g => g.ReleaseYear),
                "price" => q.OrderBy(g => g.Price),
                _ => q.OrderBy(g => g.Id)
            };

            return Ok(await q.ToListAsync());
        }

        // GET: api/Games/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Game>> GetGame(int id)
        {
            var game = await _context.Games.FindAsync(id);

            if (game == null)
            {
                return NotFound();
            }

            return game;
        }

        // PUT: api/Games/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutGame(int id,[FromBody] Game gameDto)
        {
            if (gameDto is null)
                return BadRequest("Body is required.");
            if (id != gameDto.Id)
                return BadRequest("Invalid Id");
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var entity = await _context.Games.FindAsync(id);
            if (entity is null) return NotFound();

            // Copy over only the fields you allow to change
            entity.Title = gameDto.Title;
            entity.Genre = gameDto.Genre;
            entity.ReleaseYear = gameDto.ReleaseYear;
            entity.Price = gameDto.Price;
            entity.InStock = gameDto.InStock;

            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GameExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        // POST: api/Games
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Game>> PostGame([FromBody] Game gameDto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            _context.Games.Add(gameDto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGame), new { id = gameDto.Id }, gameDto);

        }

        // DELETE: api/Games/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGame(int id)
        {
            var game = await _context.Games.FindAsync(id);
            if (game == null)
            {
                return NotFound();
            }

            _context.Games.Remove(game);

            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                // If it vanished between Find and SaveChanges
                if (!GameExists(id)) return NotFound();
                throw;
            }
        }

        private bool GameExists(int id)
        {
            return _context.Games.Any(e => e.Id == id);
        }
    }
}
