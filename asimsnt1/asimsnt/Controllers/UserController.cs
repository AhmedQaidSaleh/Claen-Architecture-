using asimnt.Application.DTOs;
using asimnt.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace asimnt.Controllers
{
    [ApiController]
    [Route("users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(AddUserRequestDto userRequestDto)
        {
            var result = await _userService.AddUser(userRequestDto);

            return Ok(result);
        }

        [HttpGet]

        public async Task<IEnumerable<AddUserResponseDto>> GetUser()
        {
            return await _userService.GetAll();
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById([FromRoute] int id)
        {
            var user = await _userService.GetUserById(id);

            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            return Ok(user);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserRequestDto userRequestDto)
        {
            try
            {
                await _userService.UpdateUser(userRequestDto);

                return NoContent();
            }
            catch (Exception ex)
            {

                return BadRequest("Unexpected Error" + ex.Message);
            }
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await _userService.DeleteUser(id);
            return NoContent();
        }
    }
}
