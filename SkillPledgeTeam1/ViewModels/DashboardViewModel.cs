using SkillPledgeTeam1.Models;

namespace SkillPledgeTeam1.ViewModels;

public class DashboardViewModel
{
    public int ProjectCount { get; init; }

    public int PledgeCount { get; init; }

    public int TotalHours { get; init; }

    public IReadOnlyList<Project> Projects { get; init; } = [];

    public IReadOnlyList<Pledge> Pledges { get; init; } = [];
}
