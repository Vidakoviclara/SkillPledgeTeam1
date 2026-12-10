using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeam1.Data;
using SkillPledgeTeam1.Models;
using SkillPledgeTeam1.ViewModels;

namespace SkillPledgeTeam1.Controllers;

[Authorize]
public class DashboardController(
    ApplicationDbContext dbContext,
    UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var projects = await dbContext.Projects
            .AsNoTracking()
            .Where(project => project.OwnerId == userId)
            .Include(project => project.SkillsNeeded)
            .Include(project => project.Pledges)
            .OrderByDescending(project => project.CreatedAt)
            .ToListAsync();

        var pledges = await dbContext.Pledges
            .AsNoTracking()
            .Where(pledge => pledge.UserId == userId)
            .Include(pledge => pledge.Project)
            .Include(pledge => pledge.Skill)
            .OrderByDescending(pledge => pledge.CreatedAt)
            .ToListAsync();

        return View(new DashboardViewModel
        {
            ProjectCount = projects.Count,
            PledgeCount = pledges.Count,
            TotalHours = pledges.Sum(pledge => pledge.Hours),
            Projects = projects,
            Pledges = pledges
        });
    }
}
