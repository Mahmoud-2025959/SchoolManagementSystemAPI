using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public record UpdateAssignmentSubmissionCommand(
    string UserId,
    Guid Id,
    UpdateAssigmentSubmissionDto Dto
) : IRequest<GetAssigmentSubmissionDto?>;
