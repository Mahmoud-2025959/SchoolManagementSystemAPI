using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public record GetAssignmentSubmissionByIdQuery(
    string UserId,
    Guid Id
) : IRequest<GetAssigmentSubmissionDto?>;
