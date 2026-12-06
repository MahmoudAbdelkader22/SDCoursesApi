using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SDCoursesApi.Data;
using SDCoursesApi.Models;

namespace SDCoursesApi.Controllers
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
        public async Task<ActionResult<List<Course>>> get()
        {
            var courses = await _context.Courses.ToListAsync();
            if (courses.Count == 0)
            {
                return NotFound();
            }
            return Ok(courses);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<List<Course>>> deleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            var remainingCourses = await _context.Courses.ToListAsync();
            return Ok(remainingCourses);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> put(int id, Course course)
        {
            if (course == null || id != course.ID)
            {
                return BadRequest();
            }

            var existingCourse = await _context.Courses.FindAsync(id);
            if (existingCourse == null)
            {
                return NotFound();
            }

            existingCourse.Crs_name = course.Crs_name;
            existingCourse.crs_desc = course.crs_desc;
            existingCourse.Duration = course.Duration;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Course>> post(Course? course)
        {
            if (course == null)
            {
                return BadRequest();
            }

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(getById), new { id = course.ID }, course);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Course>> getById(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }

        [HttpGet("{name}")]
        public async Task<ActionResult<Course>> couseByName(string name)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Crs_name == name);
            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }
    }
}

