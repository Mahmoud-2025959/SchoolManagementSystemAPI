using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Assignments;

public record CreateAssignmentCommand(
    string UserId,
    CreateAssignmentDto Dto
) : IRequest<AssignmentDto>;
