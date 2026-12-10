using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeam1.Data;
using SkillPledgeTeam1.Models;
using SkillPledgeTeam1.ViewModels;

namespace SkillPledgeTeam1.Controllers;

[Authorize]
public class PledgesController(
    ApplicationDbContext dbContext,
    UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Create(int? projectId)
    {
        if (projectId is null)
        {
            return NotFound();
        }

        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(item => item.SkillsNeeded)
            .Include(item => item.Pledges)
            .FirstOrDefaultAsync(item => item.Id == projectId);

        if (project is null)
        {
            return NotFound();
        }

        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var viewModel = CreateViewModel(project);
        ViewData["PledgeError"] = GetPledgeError(project, userId, null);

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PledgeFormViewModel viewModel)
    {
        var project = await dbContext.Projects
            .Include(item => item.SkillsNeeded)
            .Include(item => item.Pledges)
            .FirstOrDefaultAsync(item => item.Id == viewModel.ProjectId);

        if (project is null)
        {
            return NotFound();
        }

        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var pledgeError = GetPledgeError(project, userId, viewModel.SkillId);
        if (pledgeError is not null)
        {
            ModelState.AddModelError(string.Empty, pledgeError);
        }

        if (!ModelState.IsValid)
        {
            PopulateProjectDetails(viewModel, project);
            return View(viewModel);
        }

        dbContext.Pledges.Add(new Pledge
        {
            ProjectId = project.Id,
            UserId = userId,
            SkillId = viewModel.SkillId!.Value,
            Hours = viewModel.Hours,
            Message = viewModel.Message,
            CreatedAt = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync();

        return RedirectToAction("Details", "Projects", new { id = project.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Withdraw(int id, string? returnUrl = null)
    {
        var pledge = await dbContext.Pledges
            .FirstOrDefaultAsync(item => item.Id == id);

        if (pledge is null)
        {
            return NotFound();
        }

        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        if (pledge.UserId != userId)
        {
            return Forbid();
        }

        dbContext.Pledges.Remove(pledge);
        await dbContext.SaveChangesAsync();

        if (Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Details", "Projects", new { id = pledge.ProjectId });
    }

    private string? GetPledgeError(Project project, string userId, int? skillId)
    {
        if (project.OwnerId == userId)
        {
            return "You cannot pledge to your own project";
        }

        if (!project.AcceptsPledges())
        {
            return "This project is not open for pledges.";
        }

        if (skillId.HasValue && project.SkillsNeeded.All(skill => skill.Id != skillId.Value))
        {
            return "This project does not need that skill";
        }

        if (skillId.HasValue && project.IsSkillCovered(skillId.Value))
        {
            return "You already offer this skill to this project";
        }

        return null;
    }

    private static PledgeFormViewModel CreateViewModel(Project project)
    {
        var viewModel = new PledgeFormViewModel
        {
            ProjectId = project.Id,
            ProjectTitle = project.Title
        };
        PopulateProjectDetails(viewModel, project);

        return viewModel;
    }

    private static void PopulateProjectDetails(PledgeFormViewModel viewModel, Project project)
    {
        viewModel.ProjectId = project.Id;
        viewModel.ProjectTitle = project.Title;
        viewModel.SkillOptions = project.SkillsNeeded
            .OrderBy(skill => skill.Name)
            .Select(skill => new SelectListItem
            {
                Value = skill.Id.ToString(),
                Text = skill.Name
            })
            .ToList();
    }
}
