using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SDCoursesApi.Data;
using SDCoursesApi.DTOs;
using SDCoursesApi.Models;

namespace SDCoursesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartmentsController(AppDbContext context)
        {
            _context = context;
        }

        // Way 1: Customize serialization options using a custom JsonConverter
        [HttpGet("serialization")]
        public async Task<IActionResult> GetDepartmentsWithSerialization()
        {
            var departments = await _context.Departments
                .Include(d => d.Courses)
                .ToListAsync();

            if (departments.Count == 0)
            {
                return NotFound();
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };
            options.Converters.Add(new DepartmentSummaryConverter());

            return new JsonResult(departments, options);
        }

        // Way 2: Using DTO
        [HttpGet("dto")]
        public async Task<ActionResult<List<DepartmentCoursesDto>>> GetDepartmentsWithDto()
        {
            var result = await _context.Departments
                .Select(d => new DepartmentCoursesDto
                {
                    DepartmentName = d.Name,
                    NoOfCourses = d.Courses.Count
                })
                .ToListAsync();

            if (result.Count == 0)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Department>> CreateDepartment(Department? department)
        {
            if (department == null)
            {
                return BadRequest();
            }

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDepartmentsWithDto), new { id = department.stID }, department);
        }
    }

    public class DepartmentSummaryConverter : JsonConverter<Department>
    {
        public override Department? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotImplementedException();
        }

        public override void Write(Utf8JsonWriter writer, Department value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("DepartmentName", value.Name);
            writer.WriteNumber("NoOfCourses", value.Courses?.Count ?? 0);
            writer.WriteEndObject();
        }
    }
}

