using EnrollmentAPI.Data;
using EnrollmentAPI.DTOs;
using EnrollmentAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnrollmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // CREATE Enrollment
        [HttpPost]
        public async Task<IActionResult> Create(EnrollmentDTO dto)
        {
            var studentExists = await _context.Students.AnyAsync(s => s.Id == dto.StudentId);
            var courseExists = await _context.Courses.AnyAsync(c => c.Id == dto.CourseId);

            if (!studentExists || !courseExists)
                return BadRequest("Invalid StudentId or CourseId");

            var enrollment = new Enrollment
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                EnrollmentDate = DateTime.Now
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            return Ok(enrollment);
        }

        // UPDATE Enrollment
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EnrollmentDTO dto)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
                return NotFound();

            enrollment.StudentId = dto.StudentId;
            enrollment.CourseId = dto.CourseId;

            await _context.SaveChangesAsync();

            return Ok(enrollment);
        }

        // GET All Enrollments (with Student & Course)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .ToListAsync();

            return Ok(enrollments);
        }

        // GET Enrollment By Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null)
                return NotFound();

            return Ok(enrollment);
        }
    }
}