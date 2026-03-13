using Microsoft.AspNetCore.Mvc;
using TaskTrackerApi.Models;
using TaskTrackerApi.Repositories;
using TaskTrackerApi.Services;

namespace TaskTrackerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public TasksController(ITaskRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public ActionResult<IEnumerable<TaskResponse>> GetAll()
    {
        var tasks = _repository.GetAll().Select(MapToResponse);
        return Ok(tasks);
    }

    [HttpPost("bug")]
    public ActionResult<TaskResponse> CreateBugReport([FromBody] CreateBugReportRequest request)
    {
        var task = new BugReportTask
        {
            Title = request.Title,
            SeverityLevel = request.SeverityLevel
        };

        task.OnTaskCompleted += t =>
            Console.WriteLine($"[Event] Task completed: {t.Title} at {DateTime.UtcNow}");

        _repository.Add(task);
        return CreatedAtAction(nameof(GetAll), MapToResponse(task));
    }

    [HttpPost("feature")]
    public ActionResult<TaskResponse> CreateFeatureRequest([FromBody] CreateFeatureRequestRequest request)
    {
        var task = new FeatureRequestTask
        {
            Title = request.Title,
            EstimatedHours = request.EstimatedHours
        };

        task.OnTaskCompleted += t =>
            Console.WriteLine($"[Event] Task completed: {t.Title} at {DateTime.UtcNow}");

        _repository.Add(task);
        return CreatedAtAction(nameof(GetAll), MapToResponse(task));
    }

    [HttpPut("{id}/complete")]
    public ActionResult<TaskResponse> CompleteTask(Guid id)
    {
        var task = _repository.GetById(id);
        if (task is null)
            return NotFound(new { message = $"Task with id {id} not found" });

        task.CompleteTask();
        return Ok(MapToResponse(task));
    }

    [HttpGet("filter/high-severity-bugs")]
    public ActionResult GetHighSeverityBugs()
    {
        var bugs = TaskFilterService.GetHighSeverityIncompleteBugs(_repository.GetAll());
        return Ok(bugs.Select(MapToResponse));
    }

    [HttpGet("filter/total-estimated-hours")]
    public ActionResult GetTotalEstimatedHours()
    {
        var totalHours = TaskFilterService.GetTotalEstimatedHoursForIncompleteFeatures(_repository.GetAll());
        return Ok(new { totalEstimatedHours = totalHours });
    }

    private static TaskResponse MapToResponse(BaseTask task) => task switch
    {
        BugReportTask bug => new TaskResponse(
            bug.Id, bug.Title, bug.CreatedAt, bug.IsCompleted,
            "BugReport", bug.SeverityLevel, null),
        FeatureRequestTask feature => new TaskResponse(
            feature.Id, feature.Title, feature.CreatedAt, feature.IsCompleted,
            "FeatureRequest", null, feature.EstimatedHours),
        _ => new TaskResponse(
            task.Id, task.Title, task.CreatedAt, task.IsCompleted,
            "Unknown", null, null)
    };
}
