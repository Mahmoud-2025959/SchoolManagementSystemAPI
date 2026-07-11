using MediatR;
using MySchool.Domain.Entities;

namespace MySchool.Application.Commands.Fees;

public record GetFeeByIdQuery(
    Guid Id
) : IRequest<Fee>;
