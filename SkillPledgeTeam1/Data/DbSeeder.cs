using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeam1.Models;

namespace SkillPledgeTeam1.Data;

public static class DbSeeder
{
    private const string DemoPassword = "Demo!2026";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        await dbContext.Database.MigrateAsync();

        if (await dbContext.Projects.AnyAsync()
            || await dbContext.Skills.AnyAsync()
            || await dbContext.Pledges.AnyAsync())
        {
            await EnsureExistingDemoUserPasswordAsync(userManager, "alex.morgan@skillpledge.local");
            await EnsureExistingDemoUserPasswordAsync(userManager, "samira.chen@skillpledge.local");
            return;
        }

        var alex = await EnsureDemoUserAsync(userManager, "alex.morgan@skillpledge.local");
        var samira = await EnsureDemoUserAsync(userManager, "samira.chen@skillpledge.local");

        var skills = new[]
        {
            "Marketing",
            "Business plan",
            "Graphic design",
            "UX design",
            "Web development",
            "Mobile development",
            "Data analysis",
            "Financial planning",
            "Legal advice",
            "Social media",
            "Photography & video",
            "Copywriting"
        }.Select(name => new Skill { Name = name }).ToList();

        await dbContext.Skills.AddRangeAsync(skills);
        await dbContext.SaveChangesAsync();

        var skillsByName = skills.ToDictionary(skill => skill.Name);
        var projects = new[]
        {
            new Project
            {
                Title = "Campus Food Rescue Network",
                Description = "Connect campus cafeterias with student volunteers to redistribute surplus meals to local community fridges.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(45)),
                Status = ProjectStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                OwnerId = alex.Id,
                SkillsNeeded = [skillsByName["Marketing"], skillsByName["Business plan"], skillsByName["Data analysis"]]
            },
            new Project
            {
                Title = "Language Exchange Connect",
                Description = "Build a welcoming peer-to-peer platform where international students can find conversation partners and practice a new language.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(60)),
                Status = ProjectStatus.InProgress,
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                OwnerId = samira.Id,
                SkillsNeeded = [skillsByName["UX design"], skillsByName["Web development"], skillsByName["Copywriting"]]
            },
            new Project
            {
                Title = "Accessible Campus Map",
                Description = "Create a mobile-friendly map highlighting step-free routes, accessible entrances, lifts, and quiet study spaces across campus.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(75)),
                Status = ProjectStatus.Open,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                OwnerId = alex.Id,
                SkillsNeeded = [skillsByName["Mobile development"], skillsByName["Graphic design"], skillsByName["Web development"]]
            },
            new Project
            {
                Title = "Student Voices Short Film Festival",
                Description = "Organize a student-led film evening showcasing short documentaries about life, culture, and belonging at university.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(90)),
                Status = ProjectStatus.Completed,
                CreatedAt = DateTime.UtcNow.AddDays(-8),
                OwnerId = samira.Id,
                SkillsNeeded = [skillsByName["Photography & video"], skillsByName["Social media"], skillsByName["Financial planning"]]
            }
        };

        await dbContext.Projects.AddRangeAsync(projects);
        await dbContext.SaveChangesAsync();

        await dbContext.Pledges.AddRangeAsync(
            new Pledge
            {
                ProjectId = projects[0].Id,
                UserId = samira.Id,
                SkillId = skillsByName["Marketing"].Id,
                Hours = 8,
                Message = "I can help plan the launch campaign and reach student groups."
            },
            new Pledge
            {
                ProjectId = projects[2].Id,
                UserId = alex.Id,
                SkillId = skillsByName["Mobile development"].Id,
                Hours = 12,
                Message = "I can prototype the map interface and accessible route filters."
            });

        await dbContext.SaveChangesAsync();
    }

    private static async Task<IdentityUser> EnsureDemoUserAsync(
        UserManager<IdentityUser> userManager,
        string email)
    {
        var user = await userManager.FindByNameAsync(email);
        if (user is null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, DemoPassword);
            EnsureSucceeded(createResult, $"Creating demo user '{email}'");
            return user;
        }

        if (!await userManager.HasPasswordAsync(user))
        {
            var passwordResult = await userManager.AddPasswordAsync(user, DemoPassword);
            EnsureSucceeded(passwordResult, $"Adding a password to demo user '{email}'");
        }

        return user;
    }

    private static async Task EnsureExistingDemoUserPasswordAsync(
        UserManager<IdentityUser> userManager,
        string email)
    {
        var user = await userManager.FindByNameAsync(email);
        if (user is not null && !await userManager.HasPasswordAsync(user))
        {
            var passwordResult = await userManager.AddPasswordAsync(user, DemoPassword);
            EnsureSucceeded(passwordResult, $"Adding a password to demo user '{email}'");
        }
    }

    private static void EnsureSucceeded(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"{operation} failed: {errors}");
        }
    }
}
