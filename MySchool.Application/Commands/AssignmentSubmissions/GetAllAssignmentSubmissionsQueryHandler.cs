using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.AssignmentSubmissions;

public class GetAllAssignmentSubmissionsQueryHandler
    : IRequestHandler<GetAllAssignmentSubmissionsQuery, IEnumerable<GetAssigmentSubmissionDto>>
{
    private readonly IAssigmentSubmissionService _submissionService;

    public GetAllAssignmentSubmissionsQueryHandler(IAssigmentSubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    public async Task<IEnumerable<GetAssigmentSubmissionDto>> Handle(
        GetAllAssignmentSubmissionsQuery request,
        CancellationToken cancellationToken)
    {
        return await _submissionService.GetAllAsync();
    }
}
