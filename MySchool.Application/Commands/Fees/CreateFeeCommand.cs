using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Fees;

public record CreateFeeCommand(
    string UserId,
    CreateNewFeeDTO Dto
) : IRequest<GetAllFeesDTO>;
