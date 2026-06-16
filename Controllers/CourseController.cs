
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;

[ApiController]
[Route("api/course")]

public class CourseController (ICourseService CourseService) : ControllerBase
{
    [HttpGet]
public async Task<IActionResult> GetAll()
    {
        var courses= await CourseService.GetAllAsync();
        return Ok(courses);

    }
    [HttpGet ("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var courses= await CourseService.GetByIdAsync(id);
        return courses is not null? Ok(courses): NotFound();
    }

[HttpPost]
public async Task<IActionResult> Create([FromBody] CreateCourseRequest request)
    {
        var reg=await CourseService.CreateAsync(request.code, request.title,request.credit);
         return CreatedAtAction(nameof(GetById), new { id = reg.id }, reg);
    }

    [HttpDelete ("{id}")]

    public async Task<IActionResult> Delete(string id)
    {
        var delete = await CourseService.DeleteAsync(id);
        return delete ? NoContent() : NotFound();

    }

}
public record CreateCourseRequest(string code, string title, int credit);