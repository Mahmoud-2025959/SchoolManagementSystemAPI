using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Assignments;

public record UpdateAssignmentCommand(
    string UserId,
    Guid Id,
    UpdateAssignmentDto Dto
) : IRequest<AssignmentDto?>;
