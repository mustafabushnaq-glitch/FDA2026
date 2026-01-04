using Application.DTOs.Course;
using Application.Services.Interface;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FDA.Controller
{
    [Authorize(Roles = FDAConst.ADMIN_ROLE)]
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }
        [HttpDelete("DeleteCourse/{courseId}")]
        public async Task<IActionResult> DeleteCourse(int courseId)
        {
            await _courseService.DeleteCourse(courseId);
            return Ok();
        }
        [HttpPut("UpdateCourse/{courseId}")]
        public async Task<IActionResult> UpdateCourse(int courseId, [FromBody] CreateCourseDto input)
        {
            await _courseService.UpdateCourse(courseId, input);
            return Ok();
        }
        [HttpPost("CreateCourse")]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDto input)
        {
            await _courseService.CreateCourse(input);
            return Ok();

        }
        [AllowAnonymous]
        [HttpGet("GetCourseByName")]
        public async Task<IActionResult> GetCourseByName(string courseName)
        {
            var course = await _courseService.GetCourseByName(courseName);
            return Ok(course);
        }

        [AllowAnonymous]
        [HttpGet("GetCourseByCategory")]
        public async Task<IActionResult> GetCourseByCategory(string courseCategory)
        {
            var course = await _courseService.GetCourseByCategory(courseCategory);
            return Ok(course);
        }
        [AllowAnonymous]
        [HttpGet("GetCourseList")]
        public async Task<IActionResult> GetCourseList()
        {
            var courses = await _courseService.GetCourseList();
            return Ok(courses);


        }

        [HttpGet("GetCourseById")]
        public async Task<IActionResult> GetCourseById(int courseId)
        {
            var course = await _courseService.GetCourseById(courseId);
            return Ok(course);
        }

    }

}
