using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FinalProject.Data;
using FinalProject.Models;

namespace FinalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoriteTeamsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FavoriteTeamsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get(int? id)
        {
            if (id == null || id == 0)
            {
                return Ok(_context.FavoriteTeams.Take(5).ToList());
            }

            var favoriteTeam = _context.FavoriteTeams.Find(id);
            if (favoriteTeam == null)
            {
                return NotFound();
            }

            return Ok(favoriteTeam);
        }

        [HttpPost]
        public IActionResult Post(FavoriteTeam favoriteTeam)
        {
            _context.FavoriteTeams.Add(favoriteTeam);
            _context.SaveChanges();

            return Ok(favoriteTeam);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, FavoriteTeam updatedFavoriteTeam)
        {
            var favoriteTeam = _context.FavoriteTeams.Find(id);
            if (favoriteTeam == null)
            {
                return NotFound();
            }
            favoriteTeam.Team = updatedFavoriteTeam.Team;
            favoriteTeam.Sport = updatedFavoriteTeam.Sport;
            favoriteTeam.TeamCity = updatedFavoriteTeam.TeamCity;
            favoriteTeam.FavoritePlayer = updatedFavoriteTeam.FavoritePlayer;
            favoriteTeam.SupportingReason = updatedFavoriteTeam.SupportingReason;
            _context.SaveChanges();
            return Ok(favoriteTeam);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var favoriteTeam = _context.FavoriteTeams.Find(id);
            if (favoriteTeam == null)
            {
                return NotFound();
            }
            _context.FavoriteTeams.Remove(favoriteTeam);
            _context.SaveChanges();
            return Ok(favoriteTeam);
        }
    }
}