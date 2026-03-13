namespace TaskTrackerApi.Models;

public record CreateBugReportRequest(string Title, string SeverityLevel);

public record CreateFeatureRequestRequest(string Title, double EstimatedHours);

public record TaskResponse(
    Guid Id,
    string Title,
    DateTime CreatedAt,
    bool IsCompleted,
    string TaskType,
    string? SeverityLevel,
    double? EstimatedHours
);
