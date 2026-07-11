using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.Auth.ChangePassword;
using MySchool.Application.Commands.Auth.Login;
using MySchool.Application.Commands.Auth.Logout;
using MySchool.Application.Commands.Auth.RefreshToken;
using MySchool.Application.Commands.Auth.Register;
using MySchool.Application.Commands.Auth.UpdateProfile;
using MySchool.Application.DTO.AuthDTO;
using MySchool.Shared.Wrappers;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{
    public class AccountController : BaseController
    {
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest dto)
        {
            var command = new RegisterCommand
            {
                Email = dto.Email,
                Password = dto.Password,
                ConfirmPassword = dto.ConfirmPassword,
                Role = dto.Role,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                City = dto.City,
                Country = dto.Country,
                Gender = dto.Gender,
                NationalId = dto.NationalId
            };
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest dto)
        {
            var command = new LoginCommand
            {
                Email = dto.Email,
                Password = dto.Password
            };
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest dto)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var userAgent = Request.Headers.UserAgent.ToString();

            var command = new RefreshTokenCommand(
                dto.Token,
                dto.DeviceId,
                dto.DeviceName,
                ipAddress,
                userAgent);

            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(Success<object?>(null, BusinessCode.Unauthorized));

            await Mediator.Send(new LogoutCommand(userId));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(Success<object?>(null, BusinessCode.Unauthorized));

            var command = new ChangePasswordCommand(userId, dto.CurrentPassword, dto.NewPassword);
            await Mediator.Send(command);
            return Ok(Success<object?>(null, BusinessCode.Success));
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateProfile(Guid Id, [FromBody] UpdateUserProfileModel model)
        {
            var command = new UpdateUserProfileCommand
            {
                Id = Id,
                UserName = model.UserName,
                Email = model.Email,
                ProfilePictureUrl = model.ProfilePictureUrl
            };
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }
    }
}
