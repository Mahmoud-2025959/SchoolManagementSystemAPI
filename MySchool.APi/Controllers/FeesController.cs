using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.Fees;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FeesController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> CreateNewFee([FromBody] CreateNewFeeDTO dTO)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new CreateFeeCommand(userId, dTO);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFeeById(Guid id)
        {
            var result = await Mediator.Send(new GetFeeByIdQuery(id));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFees()
        {
            var result = await Mediator.Send(new GetAllFeesQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFee(Guid id, [FromBody] UpdateFeeDTO dTO)
        {
            var command = new UpdateFeeCommand(id, dTO);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFee(Guid id)
        {
            await Mediator.Send(new DeleteFeeCommand(id));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }
    }
}
