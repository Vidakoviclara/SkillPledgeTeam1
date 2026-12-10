namespace SkillPledgeTeam1.Models;

public static class ProjectRules
{
    // Returns whether the project deadline is before today.
    public static bool IsDeadlinePassed(this Project project) => project.DaysLeft() < 0;

    // Returns the number of calendar days until the project deadline.
    public static int DaysLeft(this Project project) =>
        project.Deadline.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;

    // Returns whether the project can currently receive pledges.
    public static bool AcceptsPledges(this Project project) =>
        project.Status == ProjectStatus.Open && !project.IsDeadlinePassed();

    // Returns whether a pledge already covers the specified skill.
    public static bool IsSkillCovered(this Project project, int skillId) =>
        project.Pledges.Any(pledge => pledge.SkillId == skillId);

    // Returns the number of distinct required skills covered by pledges.
    public static int SkillsCoveredCount(this Project project) =>
        project.SkillsNeeded.Select(skill => skill.Id).Distinct().Count(project.IsSkillCovered);

    // Returns the rounded percentage of distinct required skills covered by pledges.
    public static int SkillsCoveredPercent(this Project project)
    {
        var totalCount = project.SkillsNeeded.Select(skill => skill.Id).Distinct().Count();
        return totalCount == 0 ? 0 : (int)Math.Round(project.SkillsCoveredCount() * 100.0 / totalCount);
    }

    // Returns the combined hours offered to the project.
    public static int TotalHours(this Project project) =>
        project.Pledges.Sum(pledge => pledge.Hours);
}
