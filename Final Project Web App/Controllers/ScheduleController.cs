using Final_Project_Web_App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Final_Project_Web_App.Controllers
{
    public class ScheduleController : Controller
    {
        private const int RegularSeasonWeeks = 18;
        private readonly TeamContext _context;
        private readonly IWebHostEnvironment _environment;

        public ScheduleController(TeamContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index(int week = 1)
        {
            week = Math.Clamp(week, 1, RegularSeasonWeeks);

            var teams = await _context.Teams
                .Where(team => team.TeamName != null)
                .OrderBy(team => team.Id)
                .ToListAsync();

            var games = new List<ScheduleGame>();
            var filePath = Path.Combine(_environment.ContentRootPath, "Data", "nfl-2026-UTC.csv");

            if (!System.IO.File.Exists(filePath))
            {
                ViewData["ScheduleError"] = "The schedule CSV file could not be found.";
            }
            else
            {
                var teamByName = teams.ToDictionary(team => team.TeamName!, StringComparer.OrdinalIgnoreCase);
                teamByName["Los Angeles Chargers"] = teamByName["LA Chargers"];

                foreach (var line in await System.IO.File.ReadAllLinesAsync(filePath))
                {
                    var fields = line.Split(',');
                    if (fields.Length < 6 || !int.TryParse(fields[1], out var round) || round != week)
                    {
                        continue;
                    }

                    if (!DateTime.TryParseExact(fields[2], new[] { "d/M/yyyy HH:mm", "dd/MM/yyyy HH:mm" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out var gameDate) ||
                        !teamByName.TryGetValue(fields[4], out var homeTeam) ||
                        !teamByName.TryGetValue(fields[5], out var awayTeam))
                    {
                        continue;
                    }

                    games.Add(new ScheduleGame
                    {
                        Week = round,
                        Day = gameDate.DayOfWeek.ToString(),
                        AwayTeam = awayTeam.TeamName!,
                        HomeTeam = homeTeam.TeamName!,
                        AwayColor = awayTeam.PrimaryColor,
                        HomeColor = homeTeam.PrimaryColor
                    });
                }
            }

            ViewData["SelectedWeek"] = week;
            ViewData["RegularSeasonWeeks"] = RegularSeasonWeeks;
            ViewData["ByeTeams"] = teams
                .Where(team => !games.Any(game => game.AwayTeam == team.TeamName || game.HomeTeam == team.TeamName))
                .Select(team => team.TeamName!)
                .ToList();

            return View(games);
        }
    }
}
