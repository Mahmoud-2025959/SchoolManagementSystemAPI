using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.Announcements;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;
using System.Security.Claims;

namespace MySchool.APi.Controllers
{
    [Authorize]
    public class AnnouncementsController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllAnnouncements()
        {
            var result = await Mediator.Send(new GetAllAnnouncementsQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAnnouncementById(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetAnnouncementByIdQuery(userId, id));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("targetType/{targetType}")]
        public async Task<IActionResult> GetAnnouncementsByTargetType(string targetType)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetAnnouncementsByTypeQuery(userId, targetType));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("createdBy/{createdById}")]
        public async Task<IActionResult> GetAnnouncementsByCreatedBy(Guid createdById)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await Mediator.Send(new GetAnnouncementsByCreatorQuery(userId, createdById));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveAnnouncements()
        {
            var result = await Mediator.Send(new GetActiveAnnouncementsQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("expired")]
        public async Task<IActionResult> GetExpiredAnnouncements()
        {
            var result = await Mediator.Send(new GetExpiredAnnouncementsQuery());
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> CreateAnnouncement([FromBody] CreateAnnouncementDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new CreateAnnouncementCommand(userId, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Created));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> UpdateAnnouncement(Guid id, [FromBody] UpdateAnnouncementDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var command = new UpdateAnnouncementCommand(userId, id, dto);
            var result = await Mediator.Send(command);
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAnnouncement(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await Mediator.Send(new DeleteAnnouncementCommand(userId, id));
            return Ok(Success<object?>(null, BusinessCode.Success));
        }
    }
}
