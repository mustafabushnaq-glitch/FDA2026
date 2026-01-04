using Application.DTOs.Student;
using Application.Services.Interface;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FDA.Controller
{
    [Authorize(Roles = FDAConst.ADMIN_ROLE)]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController: ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("GetStudentList")]
        public async Task<IActionResult> GetAllStudents()
        {
            var student = await _studentService.GetAllStudents();
            return Ok(student);
        }
        [HttpPost("CreateStudent")]
        public async Task<IActionResult> CreateStudent([FromBody] RegisterStudentDto input)
        {
            await _studentService.CreateStudent(input);
            return Ok();
        }


        [Authorize(Roles = FDAConst.STUDENT_ROLE)]
        [HttpPut("UpdateStudent/{id}")]
        public async Task<IActionResult> UpdateStudent(int id,[FromBody] UpdateStudentDto input)
        {
            await _studentService.UpdateStudent(id,input);
            return Ok();
        }





        [HttpGet("GetStudentById")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _studentService.GetStudentById(id);
            return Ok(student);
        }



        [HttpDelete("DeleteStudent/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            await _studentService.DeleteUser(id);
            return Ok();
        }

        




    }
}
