using EnrollmentAPI.Data;
using EnrollmentAPI.DTOs;
using EnrollmentAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnrollmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE Course
        [HttpPost]
        public async Task<IActionResult> Create(CourseDTO dto)
        {
            var course = new Course
            {
                CourseName = dto.CourseName,
                Credits = dto.Credits
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return Ok(course);
        }

        // UPDATE Course
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CourseDTO dto)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return NotFound();

            course.CourseName = dto.CourseName;
            course.Credits = dto.Credits;

            await _context.SaveChangesAsync();

            return Ok(course);
        }

        // GET All Courses
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _context.Courses.ToListAsync();
            return Ok(courses);
        }

        // GET Course By Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return NotFound();

            return Ok(course);
        }
    }
}