using TaskTrackerApi.Models;

namespace TaskTrackerApi.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<BaseTask> _tasks = new();

    public IEnumerable<BaseTask> GetAll() => _tasks;

    public BaseTask? GetById(Guid id) => _tasks.FirstOrDefault(t => t.Id == id);

    public void Add(BaseTask task) => _tasks.Add(task);
}
