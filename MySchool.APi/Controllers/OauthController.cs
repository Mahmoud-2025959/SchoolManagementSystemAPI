using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.DTO.AuthDTO;
using MySchool.Application.DTO.AuthDTO.Command;

namespace MySchool.APi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly IMediator _mediator;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IMediator mediator,ILogger<AccountController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest dto)
        {
            try
            {
                _logger.LogInformation("Received registration request for email: {Email}", dto.Email);
                var result = await _mediator.Send(new RegisterCommand(dto));
                if (result == null)
                {
                    _logger.LogWarning("Registration failed for email: {Email}", dto.Email);
                    return BadRequest(new { message = "Registration failed." });
                }
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Registration error for email: {Email} - {Error}", dto.Email, ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest dto)
        {
            if(!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid login model state for email: {Email}", dto.Email);
                return BadRequest(ModelState);
            }
            try
            {
                _logger.LogInformation("Received login request for email: {Email}", dto.Email);
                var result = await _mediator.Send(new LoginCommand(dto));
                if (result == null)
                {
                    _logger.LogWarning("Login failed for email: {Email}", dto.Email);
                    return Unauthorized(new { message = "Invalid credentials." });
                }
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning("Login error for email: {Email} - {Error}", dto.Email, ex.Message);
                return Unauthorized(new { message = ex.Message });
            }
        }

        [Authorize] // Only authenticated users can update profile
        [HttpPut("update")]
        public async Task<IActionResult> UpdateProfile(Guid Id,[FromBody] UpdateUserProfileModel model)
        {
            var command = new UpdateUserProfileCommand(Id,model);
            var result = await _mediator.Send(command);

            if (result.Succeeded)
                return Ok(result);

            return BadRequest(result);
        }
    }
}
