using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeam1.Data;
using SkillPledgeTeam1.Models;
using SkillPledgeTeam1.ViewModels;
using System.Diagnostics;

namespace SkillPledgeTeam1.Controllers
{
    public class HomeController(ApplicationDbContext dbContext) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel
            {
                OpenProjectsCount = await dbContext.Projects
                    .AsNoTracking()
                    .CountAsync(project => project.Status == ProjectStatus.Open),
                PledgesCount = await dbContext.Pledges
                    .AsNoTracking()
                    .CountAsync(),
                PledgedHours = await dbContext.Pledges
                    .AsNoTracking()
                    .SumAsync(pledge => (int?)pledge.Hours) ?? 0,
                SkillsCoveredCount = await dbContext.Projects
                    .AsNoTracking()
                    .SelectMany(project => project.SkillsNeeded
                        .Where(skill => project.Pledges.Any(pledge => pledge.SkillId == skill.Id)))
                    .CountAsync(),
                NewestOpenProjects = await dbContext.Projects
                    .AsNoTracking()
                    .Where(project => project.Status == ProjectStatus.Open)
                    .OrderByDescending(project => project.CreatedAt)
                    .ThenByDescending(project => project.Id)
                    .Take(3)
                    .Select(project => new HomeProjectViewModel
                    {
                        Id = project.Id,
                        Title = project.Title,
                        Description = project.Description,
                        Status = project.Status
                    })
                    .ToListAsync()
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
