using MediatR;

namespace MySchool.Application.Commands.Fees;

public record DeleteFeeCommand(
    Guid Id
) : IRequest<Unit>;
