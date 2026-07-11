using Microsoft.EntityFrameworkCore;
using TmsApi.Data;
using TmsApi.Entities;

public interface IStudentService{   
    Task<StudentRecord> CreateAsync(string name, string email);
    Task<StudentRecord?> GetByIdAsync(string id);
    Task<IReadOnlyList<StudentRecord>> GetAllAsync();
    Task<bool> DeleteAsync(string id);
    
}

public class StudentService : IStudentService
{
    private readonly Dictionary<string, StudentRecord> _store = new();
    private readonly ILogger<StudentService> _logger;

    public StudentService(ILogger<StudentService> logger)
    {
        _logger = logger;
    }

    public Task<StudentRecord> CreateAsync(string name, string email)
    {
        var existing = _store.Values
            .FirstOrDefault(s => s.Email == email);

        if (existing != null)
        {
            _logger.LogWarning("Duplicate registration attempt {Email} already exists (record {StudentId})",
                email,
            existing.Id);
            return Task.FromResult(existing);
        }

        var id= Guid.NewGuid().ToString("N")[..8];

        var record = new StudentRecord(
            id,
            name,
            email,
            DateTime.UtcNow);
        _store[id] = record;

        _logger.LogInformation(
            "Registered student {Name} with {Email} record {StudentId}",
            id,
            name,
            email);

        return Task.FromResult(record);
    }

    public Task<StudentRecord?> GetByIdAsync(string id)
    {   
        _store.TryGetValue(id, out var record);
        if (record is null)
        {
            _logger.LogWarning("Student record {StudentId} not found", id);
        }
        return Task.FromResult(record);
    }

    public Task<IReadOnlyList<StudentRecord>> GetAllAsync()
    {
        IReadOnlyList<StudentRecord> records = _store.Values.ToList();
        return Task.FromResult(records);    
    }

    public Task<bool> DeleteAsync(string id)
    {
        var removed = _store.Remove(id);
        if (removed)
        {
            _logger.LogInformation("Deleted student record {StudentId}", id);
        }
        else
        {
            _logger.LogWarning("Failed to delete student record {StudentId} not found", id);
        }
        return Task.FromResult(removed);
    }

 
}