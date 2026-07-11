using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public record CreateAssignmentSubmissionCommand(
    string UserId,
    CreateAssigmentSubmissionDto Dto
) : IRequest<GetAssigmentSubmissionDto>;
