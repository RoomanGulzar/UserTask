using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task.Core.DTO;
using Task.Core.Services;
using Task.Data.Entities;

namespace Task.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpPost]
        public async Task<IActionResult> Add([FromBody] UserDto user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _userService.AddAsync(user);
            if (result == null)
            {
                return BadRequest("Could not add user.");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] UpdateUserDto user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _userService.UpdateAsync(user);
            if (result == null)
            {
                return NotFound("User not found.");
            }
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _userService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _userService.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound("User not found.");
            }
            return Ok(result);
        }



        [HttpGet]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            var paginationModel = new Core.Helpers.Pagination.PaginationModel
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search
            };
            var result = await _userService.GetPagedUsers(paginationModel);
            return Ok(result);
        }   


    }
}
