using SkillPledgeTeam1.Models;

namespace SkillPledgeTeam1.ViewModels;

public class HomeViewModel
{
    public int OpenProjectsCount { get; set; }

    public int PledgesCount { get; set; }

    public int PledgedHours { get; set; }

    public int SkillsCoveredCount { get; set; }

    public IReadOnlyList<HomeProjectViewModel> NewestOpenProjects { get; set; } = [];
}

public class HomeProjectViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ProjectStatus Status { get; set; }
}
