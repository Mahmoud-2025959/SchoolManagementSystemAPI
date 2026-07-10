using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.APi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService service,ILogger<UsersController> logger)
        {
            _service = service;
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var Result = await _service.GetAllUsers();
                if (Result == null || !Result.Any())
                {
                    _logger.LogInformation("No Users Found");
                    return NotFound("No Users found.");
                }
                return Ok(Result);
            }catch (Exception ex)
            {
                _logger.LogError($"Error occurred while GetAll department: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var Result = await _service.GetUserbyId(id);
                if (Result == null)
                {
                    _logger.LogInformation($"No Users With id {id} Found");
                    return NotFound($"No Users With id {id} Found");
                }
                return Ok(Result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while GetAll department: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateNewUser([FromBody] CreateNewUserDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var Result = await _service.CreateUser(dto);
                if (Result == null)
                {
                    _logger.LogError("New  User creation failed");
                    return BadRequest("Failed to create User");
                }
                return CreatedAtAction(nameof(GetUserById), new { id = Result.Id }, Result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while adding User: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            try
            {
                var UpdatedUser = await _service.GetUserbyId(id);
                if(UpdatedUser == null)
                {
                    _logger.LogError("New  User creation failed");
                    return BadRequest("Failed to create User");
                }
               
                var updateDto = new UpdateUserDTO
                {
                   
                    UserName = dto.UserName,
                    Role = dto.Role,
                    PasswordHash = dto.PasswordHash,
                    Email = dto.Email,
                    Gender = dto.Gender,
                    DOB = dto.DOB,
                    NationalId = dto.NationalId,
                    Address = dto.Address,
                    PhoneNumber = dto.PhoneNumber,                  
                    UpdatedAt =DateTime.UtcNow,
                    LastActiveTime = DateTime.UtcNow
                };
                var updatedSuccesed = await _service.UpdateUser(id,updateDto);
               
                return Ok(updatedSuccesed);
            

            }
            catch(Exception ex)
            {
                _logger.LogError($"Error occurred while Updatting User: {ex.Message}", ex);
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            try
            {
                var user = await _service.GetUserbyId(id);
                if (user == null)
                {
                    _logger.LogInformation($"No user found with id {id}");
                    return NotFound($"No user found with id {id}");
                }

                await _service.DeleteUser(id);
                return Ok("Deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while deleting user with id {id}: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred while processing your request. Please try again later.");
            }

        }

    }
}
