using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.Users;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await Mediator.Send(new GetAllUsersQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var result = await Mediator.Send(new GetUserByIdQuery(id));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost]
        public async Task<IActionResult> CreateNewUser([FromBody] CreateNewUserDTO dto)
        {
            var command = new CreateUserCommand(dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserDTO dto)
        {
            var command = new UpdateUserCommand(id, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            await Mediator.Send(new DeleteUserCommand(id));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }
    }
}
