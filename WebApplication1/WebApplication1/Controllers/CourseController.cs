using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Context;
using WebApplication1.Data.Models;


namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> get()
        {
            var courses = await _context.Courses.ToListAsync();

            if (courses.Count == 0)
                return NotFound();

            return Ok(courses);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> deleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound();

            _context.Courses.Remove(course);

            await _context.SaveChangesAsync();

            var courses = await _context.Courses.ToListAsync();

            return Ok(courses);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> put(int id, Course course)
        {
            if (id != course.Id)
                return BadRequest();

            var existingCourse = await _context.Courses.FindAsync(id);

            if (existingCourse == null)
                return NotFound();

            existingCourse.Name = course.Name;
            existingCourse.Description = course.Description;
            existingCourse.Duration = course.Duration;

            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpPost]
        public async Task<IActionResult> post(Course course)
        {
            if (course == null)
                return BadRequest();

            _context.Courses.Add(course);

            await _context.SaveChangesAsync();

            return StatusCode(201, course);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getById(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound();

            return Ok(course);
        }

        [HttpGet("name/{name}")]
        public async Task<IActionResult> couseByName(string name)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Name == name);

            if (course == null)
                return NotFound();

            return Ok(course);
        }
    }
}