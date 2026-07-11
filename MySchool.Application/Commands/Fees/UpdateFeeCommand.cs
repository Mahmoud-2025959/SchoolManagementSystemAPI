using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Fees;

public record UpdateFeeCommand(
    Guid Id,
    UpdateFeeDTO Dto
) : IRequest<GetAllFeesDTO>;
