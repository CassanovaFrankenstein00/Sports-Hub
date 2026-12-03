using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sports_Hub.Data;
using Sports_Hub.Models;

namespace Sports_Hub.Controllers
{
    public class TeamsController : Controller
    {
        private readonly SportsHubContext _context;

        public TeamsController(SportsHubContext context)
        {
            _context = context;
        }

        // GET: Teams
        public async Task<IActionResult> Index(
    string? searchString, string? sortOrder, int? leagueId)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentSort"] = sortOrder;

            ViewData["CurrentLeague"] = leagueId;
            ViewBag.Leagues = new SelectList(
                _context.Leagues, "LeagueId", "LeagueName", leagueId);

            ViewData["NameSort"] =
                sortOrder == "name" ? "name_desc" : "name";

            ViewData["WinsSort"] =
                sortOrder == "wins" ? "wins_desc" : "wins";

            ViewData["LossesSort"] =
                sortOrder == "losses" ? "losses_desc" : "losses";

            var teams = _context.Teams
                .Include(t => t.League)
                .AsQueryable();

            // Filter teams by league
            if (leagueId.HasValue)
            {
                teams = teams.Where(t => t.LeagueId == leagueId.Value);
            }
            // Search
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                teams = teams.Where(t => t.TeamName.Contains(searchString));
            }

            // Sorting
            switch (sortOrder)
            {
                case "name_desc":
                    teams = teams.OrderByDescending(t => t.TeamName);
                    break;

                case "wins":
                    teams = teams.OrderBy(t => t.Wins);
                    break;

                case "wins_desc":
                    teams = teams.OrderByDescending(t => t.Wins);
                    break;

                case "losses":
                    teams = teams.OrderBy(t => t.Losses);
                    break;

                case "losses_desc":
                    teams = teams.OrderByDescending(t => t.Losses);
                    break;

                default:
                    teams = teams.OrderBy(t => t.TeamName);
                    break;
            }

            return View(await teams.ToListAsync());
        }

        // GET: Teams/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var team = await _context.Teams
                .Include(t => t.League)
                .FirstOrDefaultAsync(m => m.TeamId == id);
            if (team == null)
            {
                return NotFound();
            }

            return View(team);
        }

        // GET: Teams/Create
        public IActionResult Create()
        {
            ViewData["LeagueId"] = new SelectList(_context.Leagues, "LeagueId", "LeagueName");
            return View();
        }

        // POST: Teams/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TeamId,TeamName,City,Stadium,Wins,Losses,LeagueId")] Team team)
        {
            if (ModelState.IsValid)
            {
                _context.Add(team);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LeagueId"] = new SelectList(_context.Leagues, "LeagueId", "LeagueName", team.LeagueId);
            return View(team);
        }

        // GET: Teams/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var team = await _context.Teams.FindAsync(id);
            if (team == null)
            {
                return NotFound();
            }
            ViewData["LeagueId"] = new SelectList(_context.Leagues, "LeagueId", "LeagueName", team.LeagueId);
            return View(team);
        }

        // POST: Teams/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TeamId,TeamName,City,Stadium,Wins,Losses,LeagueId")] Team team)
        {
            if (id != team.TeamId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(team);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TeamExists(team.TeamId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["LeagueId"] = new SelectList(_context.Leagues, "LeagueId", "LeagueName", team.LeagueId);
            return View(team);
        }

        // GET: Teams/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var team = await _context.Teams
                .Include(t => t.League)
                .FirstOrDefaultAsync(m => m.TeamId == id);
            if (team == null)
            {
                return NotFound();
            }

            return View(team);
        }

        // POST: Teams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team != null)
            {
                _context.Teams.Remove(team);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TeamExists(int id)
        {
            return _context.Teams.Any(e => e.TeamId == id);
        }
    }
}