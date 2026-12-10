using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeam1.Data;
using SkillPledgeTeam1.Models;
using SkillPledgeTeam1.ViewModels;

namespace SkillPledgeTeam1.Controllers;

public class ProjectsController(
    ApplicationDbContext dbContext,
    UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Index(string? search, int? skillId, string? sort)
    {
        IQueryable<Project> query = dbContext.Projects
            .AsNoTracking()
            .Where(project => project.Status == ProjectStatus.Open);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim();
            query = query.Where(project =>
                project.Title.Contains(searchTerm)
                || project.Description.Contains(searchTerm));
        }

        if (skillId.HasValue)
        {
            query = query.Where(project =>
                project.SkillsNeeded.Any(skill => skill.Id == skillId.Value));
        }

        var sortOrder = sort?.ToLowerInvariant();
        query = sortOrder switch
        {
            "deadline" => query.OrderBy(project => project.Deadline),
            "popular" => query.OrderByDescending(project => project.Pledges.Count),
            _ => query.OrderByDescending(project => project.CreatedAt)
        };

        var projects = await query
            .Include(project => project.Owner)
            .Include(project => project.SkillsNeeded)
            .Include(project => project.Pledges)
            .ToListAsync();

        ViewData["Search"] = search;
        ViewData["Sort"] = sortOrder is "deadline" or "popular" ? sortOrder : "newest";
        ViewData["AvailableSkills"] = await dbContext.Skills
            .AsNoTracking()
            .OrderBy(skill => skill.Name)
            .Select(skill => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = skill.Id.ToString(),
                Text = skill.Name,
                Selected = skillId == skill.Id
            })
            .ToListAsync();

        return View(projects);
    }

    [Authorize]
    public async Task<IActionResult> Create()
    {
        var viewModel = new ProjectFormViewModel();
        await LoadAvailableSkillsAsync(viewModel);

        return View(viewModel);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectFormViewModel viewModel)
    {
        if (viewModel.SelectedSkillIds.Count == 0)
        {
            ModelState.AddModelError(
                nameof(viewModel.SelectedSkillIds),
                "Choose at least one skill");
        }

        if (viewModel.Deadline.HasValue
            && DateOnly.FromDateTime(viewModel.Deadline.Value) <= DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(
                nameof(viewModel.Deadline),
                "The deadline must be in the future");
        }

        var selectedSkillIds = viewModel.SelectedSkillIds.Distinct().ToList();
        var selectedSkills = selectedSkillIds.Count == 0
            ? []
            : await dbContext.Skills
                .Where(skill => selectedSkillIds.Contains(skill.Id))
                .ToListAsync();

        if (selectedSkills.Count != selectedSkillIds.Count
            || selectedSkillIds.Count != viewModel.SelectedSkillIds.Count)
        {
            ModelState.AddModelError(
                nameof(viewModel.SelectedSkillIds),
                "Choose at least one skill");
        }

        if (!ModelState.IsValid)
        {
            await LoadAvailableSkillsAsync(viewModel);
            return View(viewModel);
        }

        var ownerId = userManager.GetUserId(User);
        if (ownerId is null)
        {
            return Challenge();
        }

        var project = new Project
        {
            Title = viewModel.Title,
            Description = viewModel.Description,
            Deadline = DateOnly.FromDateTime(viewModel.Deadline!.Value),
            Status = ProjectStatus.Open,
            OwnerId = ownerId,
            SkillsNeeded = selectedSkills
        };

        dbContext.Projects.Add(project);
        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = project.Id });
    }

    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var project = await dbContext.Projects
            .Include(item => item.SkillsNeeded)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!IsOwner(project))
        {
            return Forbid();
        }

        var viewModel = new ProjectFormViewModel
        {
            Id = project.Id,
            Title = project.Title,
            Description = project.Description,
            Deadline = project.Deadline.ToDateTime(TimeOnly.MinValue),
            Status = project.Status,
            SelectedSkillIds = project.SkillsNeeded.Select(skill => skill.Id).ToList()
        };

        await LoadAvailableSkillsAsync(viewModel);
        ViewData["ShowStatus"] = true;

        return View(viewModel);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProjectFormViewModel viewModel)
    {
        var project = await dbContext.Projects
            .Include(item => item.SkillsNeeded)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!IsOwner(project))
        {
            return Forbid();
        }

        if (viewModel.Deadline.HasValue
            && DateOnly.FromDateTime(viewModel.Deadline.Value) != project.Deadline
            && DateOnly.FromDateTime(viewModel.Deadline.Value) <= DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(
                nameof(viewModel.Deadline),
                "A changed deadline must be in the future");
        }

        if (!Enum.IsDefined(typeof(ProjectStatus), viewModel.Status))
        {
            ModelState.AddModelError(nameof(viewModel.Status), "Choose a valid status");
        }

        if (viewModel.SelectedSkillIds.Count == 0)
        {
            ModelState.AddModelError(
                nameof(viewModel.SelectedSkillIds),
                "Choose at least one skill");
        }

        var selectedSkillIds = viewModel.SelectedSkillIds.Distinct().ToList();
        var selectedSkills = selectedSkillIds.Count == 0
            ? []
            : await dbContext.Skills
                .Where(skill => selectedSkillIds.Contains(skill.Id))
                .ToListAsync();

        if (selectedSkills.Count != selectedSkillIds.Count
            || selectedSkillIds.Count != viewModel.SelectedSkillIds.Count)
        {
            ModelState.AddModelError(
                nameof(viewModel.SelectedSkillIds),
                "Choose at least one skill");
        }

        if (!ModelState.IsValid)
        {
            await LoadAvailableSkillsAsync(viewModel);
            ViewData["ShowStatus"] = true;
            return View(viewModel);
        }

        project.Title = viewModel.Title;
        project.Description = viewModel.Description;
        project.Deadline = DateOnly.FromDateTime(viewModel.Deadline!.Value);
        project.Status = viewModel.Status;
        project.SkillsNeeded.Clear();
        project.SkillsNeeded.AddRange(selectedSkills);

        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = project.Id });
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

        ViewData["CurrentUserId"] = userManager.GetUserId(User);

        return View(project);
    }

    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(item => item.Pledges)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!IsOwner(project))
        {
            return Forbid();
        }

        return View(project);
    }

    [HttpPost]
    [ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var project = await dbContext.Projects
            .FirstOrDefaultAsync(item => item.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!IsOwner(project))
        {
            return Forbid();
        }

        dbContext.Projects.Remove(project);
        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool IsOwner(Project project)
    {
        return project.OwnerId == userManager.GetUserId(User);
    }

    private async Task LoadAvailableSkillsAsync(ProjectFormViewModel viewModel)
    {
        viewModel.AvailableSkills = await dbContext.Skills
            .AsNoTracking()
            .OrderBy(skill => skill.Name)
            .Select(skill => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = skill.Id.ToString(),
                Text = skill.Name
            })
            .ToListAsync();
    }
}
