using AutoMapper;
using Course.DTOs;
using Course.EF;
using Course.Guard;
using Course.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Course.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CoursesController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("")]
        public IActionResult GetCourses()
        {
            var courses = _context.Courses.Include(c => c.Sections).ToList();
            var courseDtos = _mapper.Map<List<CreateCourseDto>>(courses);
            return StatusCode(200, courseDtos);
        }

        [HttpPost("")]
        [SessionAuthorizer]
        public IActionResult CreateCourse(CreateCourseDto createDto)
        {
            var existingCourse = _context.Courses.FirstOrDefault(c => c.CourseCode == createDto.CourseCode);
            if (existingCourse != null)
            {
                return StatusCode(409, new { message = "Course with this code already exists" });
            }

            var course = _mapper.Map<Course>(createDto);
            _context.Courses.Add(course);
            _context.SaveChanges();

            var responseDto = _mapper.Map<CreateCourseDto>(course);
            return CreatedAtAction(nameof(GetCourses), new { id = course.Id }, responseDto);
        }

        [HttpPatch("{id}")]
        [SessionAuthorizer]
        public IActionResult UpdateCourse(int id, UpdateCourseDto updatedCourse)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
            {
                return NotFound();
            }
            else
            {
                course.Name = updatedCourse.Name;
                course.CourseCode = updatedCourse.CourseCode;
                course.Type = updatedCourse.Type;
                course.Credit = updatedCourse.Credit;
                course.SemesterId = updatedCourse.SemesterId;
                _context.SaveChanges();
                return StatusCode(200, new { message = "Course updated successfully" });
            }
        }

        [HttpDelete("{id}")]
        [SessionAuthorizer]
        public IActionResult DeleteCourse(int id)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();
            return NoContent();
        }
    }
}