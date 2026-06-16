using Microsoft.Extensions.Logging;


public interface ICourseService
{
    Task<CourseRecord> CreateAsync(string code, string title, int credit);
    Task<CourseRecord?> GetByIdAsync(string id);
    Task<IReadOnlyList<CourseRecord>> GetAllAsync();
    Task<bool> DeleteAsync(string id);
}

public class CourseService :ICourseService
{
    private readonly Dictionary<string, CourseRecord> _store = new();
    private readonly ILogger<CourseService> _logger;
    public CourseService(ILogger<CourseService> logger)
    {
        _logger = logger;
    }

    public Task<CourseRecord> CreateAsync(string code, string title, int credit)
    {
        var existing = _store.Values.FirstOrDefault(c => c.code == code);
        if (existing is not null)
        {
            _logger.LogWarning(
                "Duplicate course creation attempt {Code} already exists (record {CourseId})",
                code,
                existing.id);

            return Task.FromResult(existing);
        }
        var id = Guid.NewGuid().ToString("N")[..8];

        var record = new CourseRecord(
            id,
            code,
            title,
            credit,
            DateTime.UtcNow);

        _store[id] = record;

        _logger.LogInformation(
            "Created course {Title} ({Code}) record {CourseId}",
            title,
            code,
            id);

        return Task.FromResult(record);
    }

public Task<CourseRecord?> GetByIdAsync(string id)
    {
        _store.TryGetValue(id, out var record);

        if(record is null)
        {
            _logger.LogWarning("Course record {CourseId} not found",id);
        }
        return Task.FromResult(record);
    }

    public Task <IReadOnlyList<CourseRecord>> GetAllAsync()
    {
        IReadOnlyList<CourseRecord> records =_store.Values.ToList();
        return Task.FromResult(records);
    }

public Task<bool> DeleteAsync(string id)
    {
        var removed = _store.Remove(id);

        if(removed)
        {
            _logger.LogWarning("Deleted course record {CourseId}", id);
        }
        else
        {
            _logger.LogWarning("Failed to delete course record {CourseId} not found", id);
        }

        return Task.FromResult(removed);
    }
}