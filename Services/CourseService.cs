using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TmsApi.Data;  
using TmsApi.Entities;

public interface ICourseService
{
    Task<Course> CreateAsync(string code, string title, int capacity);
    Task<Course?> GetByIdAsync(int id);
    Task<IReadOnlyList<Course>> GetAllAsync();
    Task<bool> DeleteAsync(int id);
    Task<List<object>> GetTopCoursesAsync(CancellationToken ct);
}

public class CourseService : ICourseService
{
    private readonly TmsDbContext _context;
    private readonly ILogger<CourseService> _logger;

    public CourseService(TmsDbContext context, ILogger<CourseService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Course> CreateAsync(string code, string title, int capacity)
    {
        var existing = await _context.Courses.FirstOrDefaultAsync(c => c.Code == code);
        if (existing is not null)
        {
            _logger.LogWarning(
                "Duplicate course creation attempt {Code} already exists (record {CourseId})",
                code,
                existing.Id);

            return existing;
        }

        var course = new Course
        {
            Code = code,
            Title = title,
            Capacity = capacity
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Created course {Title} ({Code}) record {CourseId}",
            title,
            code,
            course.Id);

        return course;
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course is null)
        {
            _logger.LogWarning("Course record {CourseId} not found", id);
        }

        return course;
    }

    public async Task<IReadOnlyList<Course>> GetAllAsync()
    {
        return await _context.Courses.ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null)
        {
            _logger.LogWarning("Failed to delete course record {CourseId} not found", id);
            return false;
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted course record {CourseId}", id);
        return true;
    }

    public async Task<List<object>> GetTopCoursesAsync(CancellationToken ct)
    {
        return await _context.Enrollments
            .GroupBy(e => e.Course.Title)
            .Select(g => new { CourseTitle = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .Cast<object>()
            .ToListAsync(ct);
    }
}
