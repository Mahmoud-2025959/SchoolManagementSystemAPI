using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Shared.Wrappers;

namespace MySchool.APi
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public abstract class BaseController : ControllerBase
    {
        private IMediator? _mediator;

        protected IMediator Mediator =>
            _mediator ??=
            HttpContext.RequestServices.GetRequiredService<IMediator>();

        protected Guid CorrelationId =>
            HttpContext.Items.TryGetValue("CorrelationId", out var value)
                ? (Guid)value!
                : Guid.Empty;

        protected Response<T> Success<T>(
            T data,
            int code = BusinessCode.Success)
        {
            var response = Response<T>.Success(data, code);
            response.CorrelationId = CorrelationId;
            return response;
        }
    }
}
