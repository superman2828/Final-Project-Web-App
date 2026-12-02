using Final_Project_Web_App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Final_Project_Web_App.Controllers
{
    public class TeamsController : Controller
    {
        private readonly TeamContext _context;

        public TeamsController(TeamContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? conference, string? division)
        {
            var teamsQuery = _context.Teams
                .Include(team => team.Conference)
                .Include(team => team.Division)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(conference))
            {
                teamsQuery = teamsQuery.Where(team => team.Conference!.ConferenceName == conference);
            }

            if (!string.IsNullOrWhiteSpace(division))
            {
                teamsQuery = teamsQuery.Where(team => team.Division!.divisionName == division);
            }

            var teams = teamsQuery
                .OrderBy(team => team.Conference!.ConferenceName)
                .ThenBy(team => team.Division!.divisionId)
                .ThenBy(team => team.TeamName)
                .ToList();

            ViewData["ConferenceFilter"] = conference;
            ViewData["DivisionFilter"] = division;

            return View(teams);
        }
    }
}
