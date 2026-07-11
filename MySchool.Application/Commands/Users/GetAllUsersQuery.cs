using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Users;

public record GetAllUsersQuery : IRequest<IEnumerable<GetAllUsersDTO>>;
