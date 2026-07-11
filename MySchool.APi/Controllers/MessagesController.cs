using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Commands.Messages;
using MySchool.Application.DTO;
using MySchool.Shared.Wrappers;

namespace MySchool.APi.Controllers
{
    [Authorize]
    public class MessagesController : BaseController
    {
        [HttpGet("conversation/{conversationId}")]
        public async Task<IActionResult> GetByConversationId(Guid conversationId)
        {
            var result = await Mediator.Send(new GetAllMessagesQuery(conversationId));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpGet("{id}/conversation/{conversationId}")]
        public async Task<IActionResult> GetById(Guid id, Guid conversationId)
        {
            var result = await Mediator.Send(new GetMessageByIdQuery(conversationId, id));
            return Ok(Success(result, BusinessCode.Success));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMessageDto dto)
        {
            var result = await Mediator.Send(new CreateMessageCommand(dto));
            return Ok(Success(result, BusinessCode.Created));
        }
    }
}
