using TaskTrackerApi.Models;

namespace TaskTrackerApi.Services;

public static class TaskFilterService
{
    public static List<BugReportTask> GetHighSeverityIncompleteBugs(IEnumerable<BaseTask> tasks)
    {
        return tasks
            .OfType<BugReportTask>()
            .Where(b => !b.IsCompleted && b.SeverityLevel.Equals("High", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(b => b.CreatedAt)
            .ToList();
    }

    public static double GetTotalEstimatedHoursForIncompleteFeatures(IEnumerable<BaseTask> tasks)
    {
        return tasks
            .OfType<FeatureRequestTask>()
            .Where(f => !f.IsCompleted)
            .Sum(f => f.EstimatedHours);
    }
}
