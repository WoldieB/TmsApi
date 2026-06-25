using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;
using TmsApi.Entities;

namespace TmsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly TmsDbContext _context;

        public CourseController(TmsDbContext context)
        {
            _context = context;
        }

        // GET: api/course
        [HttpGet]
        public async Task<IActionResult> GetAllCourses(CancellationToken cancellationToken = default)
        {
            var courses = await _context.Courses
                .Include(c => c.Enrollments) // eager load enrollments
                .ToListAsync(cancellationToken);

            return Ok(courses);
        }

        // GET: api/course/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(int id, CancellationToken cancellationToken = default)
        {
            var course = await _context.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (course == null)
                return NotFound();

            return Ok(course);
        }

        // POST: api/course
        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromBody] Course course, CancellationToken cancellationToken = default)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync(cancellationToken);
            return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, course);
        }

        // PUT: api/course/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] Course course, CancellationToken cancellationToken = default)
        {
            if (id != course.Id)
                return BadRequest();

            _context.Entry(course).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        // DELETE: api/course/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id, CancellationToken cancellationToken = default)
        {
            var course = await _context.Courses.FindAsync(new object[] { id }, cancellationToken);
            if (course == null)
                return NotFound();

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        // GET: api/course/top
        [HttpGet("top")]
        public async Task<IActionResult> GetTopCourses(CancellationToken cancellationToken = default)
        {
            var topCourses = await _context.Courses
                .Select(c => new
                {
                    c.Title,
                    EnrollmentCount = c.Enrollments.Count
                })
                .OrderByDescending(x => x.EnrollmentCount)
                .Take(5)
                .ToListAsync(cancellationToken);

            return Ok(topCourses);
        }
    }
}
