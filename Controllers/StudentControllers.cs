using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;
using TmsApi.Entities;

namespace TmsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly TmsDbContext _context;

        public StudentController(TmsDbContext context)
        {
            _context = context;
        }

        // GET: api/student/paged?page=1
        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedStudents(int page = 1, CancellationToken cancellationToken = default)
        {
            var students = await _context.Students
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .Skip((page - 1) * 20)
                .Take(20)
                .ToListAsync(cancellationToken);

            return Ok(students);
        }

        // GET: api/student/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id, CancellationToken cancellationToken = default)
        {
            var student = await _context.Students
                .Include(s => s.Enrollments) // eager load enrollments
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // POST: api/student
        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] Student student, CancellationToken cancellationToken = default)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync(cancellationToken);
            return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
        }

        // PUT: api/student/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] Student student, CancellationToken cancellationToken = default)
        {
            if (id != student.Id)
                return BadRequest();

            _context.Entry(student).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        // DELETE: api/student/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id, CancellationToken cancellationToken = default)
        {
            var student = await _context.Students.FindAsync(new object[] { id }, cancellationToken);
            if (student == null)
                return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
    }
}
