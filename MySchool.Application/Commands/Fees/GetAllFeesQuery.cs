using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Fees;

public record GetAllFeesQuery : IRequest<IEnumerable<GetAllFeesDTO>>;
