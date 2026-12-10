using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeam1.Data;
using SkillPledgeTeam1.Models;

namespace SkillPledgeTeam1.Controllers;

public class ProjectsController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        var projects = await dbContext.Projects
            .AsNoTracking()
            .Where(project => project.Status == ProjectStatus.Open)
            .Include(project => project.Owner)
            .Include(project => project.SkillsNeeded)
            .OrderByDescending(project => project.CreatedAt)
            .ToListAsync();

        return View(projects);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(item => item.Owner)
            .Include(item => item.SkillsNeeded)
            .Include(item => item.Pledges)
                .ThenInclude(pledge => pledge.Skill)
            .Include(item => item.Pledges)
                .ThenInclude(pledge => pledge.User)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        return View(project);
    }
}
