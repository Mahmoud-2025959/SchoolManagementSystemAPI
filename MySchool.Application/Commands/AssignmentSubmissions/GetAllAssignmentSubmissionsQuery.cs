using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public record GetAllAssignmentSubmissionsQuery : IRequest<IEnumerable<GetAssigmentSubmissionDto>>;
