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
    public class UserController : ControllerBase
    {
        private readonly IUserservice _userService;
        public UserController(IUserservice userService)
        {
            _userService = userService;
        }
       
        [HttpPut("UpdateUser/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateStudentDto user)
        {
            await _userService.UpdateUser(id, user);
            return Ok();
        }

    }   


}
